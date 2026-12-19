using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LogReader
{
    public partial class LogReaderComponent : Component
    {
        private readonly SynchronizationContext _context;
        private readonly SendOrPostCallback _postCallbackLogChanged;
        private readonly SendOrPostCallback _postCallbackAlertConditionOccurred;

        private const int MaxInitialLines = 1000;

        private CancellationTokenSource _cts;
        private Task _mainTask = Task.CompletedTask;
        private readonly ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(initialState: true);

        public LogReaderComponent() : this(null)
        {
        }

        public LogReaderComponent(IContainer container)
        {
            container?.Add(this);

            InitializeComponent();

            _context = SynchronizationContext.Current;
            _postCallbackLogChanged = OnLogChanged;
            _postCallbackAlertConditionOccurred = _ => AlertConditionOcurred?.Invoke(this, EventArgs.Empty);
        }

        private void OnLogChanged(object args)
        {
            try
            {
                LogChanged?.Invoke(this, new LogChangedEventArgs((string)args));
            }
            catch { }
        }

        [Description("Occurs when new text is read from the current log file.")]
        public event EventHandler<LogChangedEventArgs> LogChanged;

        [Description("Occurs when starts to listening to a new log file.")]
        public event EventHandler<LogFileChangedEventArgs> LogFileChanged;

        [Description("Occurs when log read detected the text specified on the property AlertCondition.")]
        public event EventHandler AlertConditionOcurred;

        [Description("Directory path of log files.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Path { get; set; }

        [Description("Determine the text in which the alert event will be triggered.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AlertCondition { get; set; }

        [Description("When defined, the AlertConditionOccured event will be triggered when a log line matches the value specified in AlertCondition property.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EnableAlertEvent { get; set; }

        [Browsable(false)]
        public bool IsPaused { get; private set; }

        private bool HasAlertCondition => EnableAlertEvent && !string.IsNullOrEmpty(AlertCondition);

        public void StartListening()
        {
            if (string.IsNullOrEmpty(Path))
            {
                throw new ArgumentNullException(nameof(Path));
            }

            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            _pauseEvent.Set();
            IsPaused = false;
            _mainTask = Task.Run(ProcessLog);
        }

        public void PauseListening()
        {
            _pauseEvent.Reset();
            IsPaused = true;
        }

        public void ResumeListening()
        {
            _pauseEvent.Set();
            IsPaused = false;
        }

        public async Task StopListeningAsync()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel();
            _pauseEvent.Set();

            try
            {
                await _mainTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        public void StopListening()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel();
            _pauseEvent.Set();
            _mainTask.Wait(3000);
        }

        private string GetMostRecentFile()
        {
            return new DirectoryInfo(Path)
                .GetFiles()
                .OrderByDescending(f => f.LastWriteTime)
                .FirstOrDefault()?.FullName;
        }

        private static string ReadLastLines(string filePath, int lineCount)
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            if (fs.Length == 0L)
            {
                return string.Empty;
            }

            var lines = new List<string>();
            var currentLine = new StringBuilder();
            long position = fs.Length;
            var buffer = new byte[8192];

            while (position > 0 && lines.Count < lineCount)
            {
                int bytesToRead = (int)Math.Min(buffer.Length, position);
                position -= bytesToRead;
                fs.Seek(position, SeekOrigin.Begin);
                int bytesRead = fs.Read(buffer, 0, bytesToRead);
                string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                for (int i = text.Length - 1; i >= 0; i--)
                {
                    if (text[i] == '\n')
                    {
                        if (currentLine.Length > 0 || lines.Count > 0)
                        {
                            var lineChars = new char[currentLine.Length];
                            for (int j = 0; j < currentLine.Length; j++)
                            {
                                lineChars[j] = currentLine[currentLine.Length - 1 - j];
                            }

                            var line = new string(lineChars).TrimEnd('\r');
                            lines.Add(line);

                            if (lines.Count >= lineCount)
                            {
                                break;
                            }
                        }

                        currentLine.Clear();
                    }
                    else
                    {
                        currentLine.Append(text[i]);
                    }
                }
            }

            if (currentLine.Length > 0 && lines.Count < lineCount)
            {
                var lineChars = new char[currentLine.Length];
                for (int k = 0; k < currentLine.Length; k++)
                {
                    lineChars[k] = currentLine[currentLine.Length - 1 - k];
                }

                lines.Add(new string(lineChars).TrimEnd('\r'));
            }

            lines.Reverse();
            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }

        private void CheckAlertCondition(string text)
        {
            if (HasAlertCondition && text.Contains(AlertCondition, StringComparison.InvariantCultureIgnoreCase))
            {
                _context.Post(_postCallbackAlertConditionOccurred, null);
            }
        }

        private void ProcessLog()
        {
            bool hasNewFile = false;
            CancellationToken token = _cts.Token;

            using var reset = new AutoResetEvent(initialState: false);
            using var fw = new FileSystemWatcher(Path)
            {
                Filter = "*.*"
            };

            fw.Changed += (s, e) => reset.Set();
            fw.Created += (s, e) =>
            {
                hasNewFile = true;
                reset.Set();
            };
            fw.EnableRaisingEvents = true;

            var waitHandles = new WaitHandle[] { reset, token.WaitHandle };

            try
            {
                while (!token.IsCancellationRequested)
                {
                    var logFile = GetMostRecentFile();
                    if (string.IsNullOrEmpty(logFile))
                    {
                        _context.Post(_postCallbackLogChanged, "Não há arquivos no diretório. Nova tentativa em 2 segundos\r\n");
                        WaitHandle.WaitAny(new WaitHandle[] { token.WaitHandle }, 2000);
                        continue;
                    }

                    do
                    {
                        _context.Post(x => LogFileChanged?.Invoke(this, new LogFileChangedEventArgs((string)x)), logFile);
                        _pauseEvent.Wait(token);

                        using var fs = new FileStream(logFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                        using var reader = new StreamReader(fs);

                        var initialText = ReadLastLines(logFile, MaxInitialLines);
                        if (!string.IsNullOrEmpty(initialText))
                        {
                            _context.Post(_postCallbackLogChanged, initialText);
                        }

                        fs.Seek(0L, SeekOrigin.End);

                        if (hasNewFile)
                        {
                            CheckAlertCondition(initialText);
                        }

                        hasNewFile = false;

                        while (!token.IsCancellationRequested)
                        {
                            _pauseEvent.Wait(token);

                            var sb = new StringBuilder();
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                if (HasAlertCondition && line.Contains(AlertCondition, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    _context.Post(_postCallbackAlertConditionOccurred, null);
                                }

                                sb.AppendLine(line);
                            }

                            if (sb.Length > 0)
                            {
                                _context.Post(_postCallbackLogChanged, sb.ToString());
                            }

                            if (WaitHandle.WaitAny(waitHandles, 1000) == 1)
                            {
                                break;
                            }

                            if (hasNewFile)
                            {
                                logFile = GetMostRecentFile();
                                break;
                            }
                        }
                    }
                    while (hasNewFile && !token.IsCancellationRequested);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                _context.Post(_postCallbackLogChanged, ex.Message);
            }
        }
    }
}
