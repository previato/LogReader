using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Windows.Forms;
using LogReader.Data;
using LogReader.Properties;
using Microsoft.EntityFrameworkCore;
using NAudio.Wave;

namespace LogReader
{
    public partial class FormMain : Form
    {
        private struct SCROLLINFO
        {
            public int cbSize;
            public int fMask;
            public int nMin;
            public int nMax;
            public int nPage;
            public int nPos;
            public int nTrackPos;
        }

        private const int SB_VERT = 1;
        private const int SIF_ALL = 23;
        private const int MaxLogTextLength = 500000;

        private WaveOut _outputDevice;
        private WaveFileReader _audioFile;
        private DateTime _lastPlayedAlert;
        private int _textSelection;
        private FileSystemWatcher _directoryWatcher;
        private string _currentLogPath;
        private bool _suppressSelectedIndexChanged;
        private bool _suppressAutoScrollChange;
        private ServiceControllerStatus? _lastKnownServiceStatus;

        public FormMain()
        {
            InitializeComponent();
            txtLog.MouseWheel += TxtLog_MouseWheel;
            txtLog.KeyDown += TxtLog_KeyDown;
        }

        [DllImport("user32.dll")]
        private static extern bool GetScrollInfo(IntPtr hWnd, int nBar, ref SCROLLINFO lpScrollInfo);

        private bool IsScrolledToBottom()
        {
            var si = new SCROLLINFO
            {
                cbSize = Marshal.SizeOf<SCROLLINFO>(),
                fMask = SIF_ALL
            };

            if (!GetScrollInfo(txtLog.Handle, SB_VERT, ref si))
            {
                return true;
            }

            return si.nPos + si.nPage >= si.nMax - 1;
        }

        private void PlayAlert()
        {
            if (DateTime.Now > _lastPlayedAlert.AddSeconds(30))
            {
                try
                {
                    var path = Path.Combine(AppContext.BaseDirectory, "alert.wav");

                    _outputDevice?.Dispose();
                    _audioFile?.Dispose();

                    _outputDevice = new WaveOut();
                    _audioFile = new WaveFileReader(path);

                    _outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;

                    _outputDevice.Init(_audioFile);
                    _outputDevice.Play();
                    _lastPlayedAlert = DateTime.Now;

                    _suppressAutoScrollChange = true;
                    chkAutoScroll.Checked = false;
                    _suppressAutoScrollChange = false;
                    _textSelection = txtLog.TextLength;

                    WinExtensions.FlashWindowEx(this);
                }
                catch { }
            }
        }

        private void UpdateDirectoryList()
        {
            var selectedPath = (lstDirectories.SelectedItem as LogDirectoryInfo)?.FullPath;
            lstDirectories.Items.Clear();

            if (!Directory.Exists(lblRootDirectory.Text))
            {
                return;
            }

            var dirs = Directory.GetDirectories(lblRootDirectory.Text) ?? Array.Empty<string>();
            Array.Sort(dirs);

            foreach (var dir in dirs)
            {
                lstDirectories.Items.Add(new LogDirectoryInfo(dir));
            }

            if (selectedPath == null)
            {
                return;
            }

            for (int j = 0; j < lstDirectories.Items.Count; j++)
            {
                if (lstDirectories.Items[j] is LogDirectoryInfo info && info.FullPath == selectedPath)
                {
                    lstDirectories.SelectedIndex = j;
                    break;
                }
            }
        }

        private void StartDirectoryWatcher(string rootPath)
        {
            StopDirectoryWatcher();

            if (Directory.Exists(rootPath))
            {
                _directoryWatcher = new FileSystemWatcher(rootPath)
                {
                    NotifyFilter = NotifyFilters.DirectoryName,
                    IncludeSubdirectories = false,
                    EnableRaisingEvents = true
                };
                _directoryWatcher.Created += OnDirectoryChanged;
                _directoryWatcher.Deleted += OnDirectoryChanged;
                _directoryWatcher.Renamed += OnDirectoryRenamed;
            }
        }

        private void StopDirectoryWatcher()
        {
            if (_directoryWatcher != null)
            {
                _directoryWatcher.EnableRaisingEvents = false;
                _directoryWatcher.Created -= OnDirectoryChanged;
                _directoryWatcher.Deleted -= OnDirectoryChanged;
                _directoryWatcher.Renamed -= OnDirectoryRenamed;
                _directoryWatcher.Dispose();
                _directoryWatcher = null;
            }
        }

        private void OnDirectoryChanged(object sender, FileSystemEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(UpdateDirectoryList);
            }
            else
            {
                UpdateDirectoryList();
            }
        }

        private void OnDirectoryRenamed(object sender, RenamedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(UpdateDirectoryList);
            }
            else
            {
                UpdateDirectoryList();
            }
        }

        private void LoadLog()
        {
            string path;
            if (lstDirectories.SelectedItem is LogDirectoryInfo dirInfo)
            {
                path = dirInfo.FullPath;
            }
            else
            {
                var itemToSelect = lstDirectories.Items.Cast<LogDirectoryInfo>().FirstOrDefault();
                lstDirectories.SelectedItem = itemToSelect;
                path = itemToSelect?.FullPath;
            }

            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            {
                MessageBox.Show(this, $"Diretório '{path}' não foi encontrado.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            Text = $"{path} - Log Reader v{version.Major}.{version.Minor}.{version.Build}";

            txtLog.Clear();

            logReaderComponent1.Path = path;
            logReaderComponent1.StartListening();

            btnBrowserRootDirectory.Enabled = false;
            UpdateReadingStatus(Color.LimeGreen, "Lendo");

            _suppressAutoScrollChange = true;
            chkAutoScroll.Checked = true;
            _suppressAutoScrollChange = false;
        }

        private void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            _audioFile?.Dispose();
            _audioFile = null;

            _outputDevice?.Dispose();
            _outputDevice = null;
        }

        private void BtnPauseResume_Click(object sender, EventArgs e)
        {
            if (logReaderComponent1.IsPaused)
            {
                logReaderComponent1.ResumeListening();
                btnPauseContinue.Text = "Pausar";
                btnBrowserRootDirectory.Enabled = false;
                UpdateReadingStatus(Color.LimeGreen, "Lendo");
            }
            else
            {
                logReaderComponent1.PauseListening();
                btnBrowserRootDirectory.Enabled = true;
                btnPauseContinue.Text = "Resume";
                UpdateReadingStatus(Color.Orange, "Pausado");
            }
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.Default.SplitterDistance = splitContainer1.SplitterDistance;
            Settings.Default.Save();

            tmrServiceStatus.Stop();
            StopDirectoryWatcher();
            logReaderComponent1.StopListening();

            _outputDevice?.Dispose();
            _audioFile?.Dispose();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            Text = $"Log Reader v{version.Major}.{version.Minor}.{version.Build}";

            using (var db = new LogReaderDbContext())
            {
                db.Database.EnsureCreated();
            }

            int savedDistance = Settings.Default.SplitterDistance;
            if (savedDistance >= splitContainer1.Panel1MinSize &&
                savedDistance <= splitContainer1.Width - splitContainer1.Panel2MinSize)
            {
                splitContainer1.SplitterDistance = savedDistance;
            }

            logReaderComponent1.AlertCondition = txtAlertCondition.Text;

            var rootDirectory = Settings.Default.RootDirectory;
            if (string.IsNullOrEmpty(rootDirectory))
            {
                lblRootDirectory.Text = "(selecione um diretório)";
            }
            else
            {
                lblRootDirectory.Text = rootDirectory;
                UpdateDirectoryList();
                StartDirectoryWatcher(rootDirectory);
            }

            tmrServiceStatus.Start();
        }

        private void TxtLog_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0 && chkAutoScroll.Checked)
            {
                _suppressAutoScrollChange = true;
                chkAutoScroll.Checked = false;
                _suppressAutoScrollChange = false;
            }
            else if (e.Delta < 0 && !chkAutoScroll.Checked)
            {
                BeginInvoke(() =>
                {
                    if (IsScrolledToBottom())
                    {
                        _suppressAutoScrollChange = true;
                        chkAutoScroll.Checked = true;
                        _suppressAutoScrollChange = false;
                    }
                });
            }
        }

        private void TxtLog_KeyDown(object sender, KeyEventArgs e)
        {
            if (chkAutoScroll.Checked && (e.KeyCode == Keys.PageUp || e.KeyCode == Keys.Up))
            {
                _suppressAutoScrollChange = true;
                chkAutoScroll.Checked = false;
                _suppressAutoScrollChange = false;
            }
        }

        private void LogReaderComponent1_LogChanged(object sender, LogChangedEventArgs e)
        {
            TrimLogText();

            if (chkAutoScroll.Checked)
            {
                txtLog.AppendText(e.Text);
            }
            else
            {
                txtLog.SuspendLayout();
                txtLog.AppendText(e.Text);
                txtLog.AppendText("\n");
                txtLog.SelectionStart = _textSelection;
                txtLog.ScrollToCaret();
                txtLog.ResumeLayout();
            }
        }

        private void TrimLogText()
        {
            if (txtLog.TextLength > MaxLogTextLength)
            {
                int trimAmount = MaxLogTextLength / 4;
                int cutIndex = txtLog.Text.IndexOf('\n', trimAmount);
                if (cutIndex < 0)
                {
                    cutIndex = trimAmount;
                }

                txtLog.SuspendLayout();
                txtLog.Text = txtLog.Text.Substring(cutIndex + 1);
                txtLog.SelectionStart = txtLog.TextLength;
                txtLog.ScrollToCaret();
                txtLog.ResumeLayout();
            }
        }

        private void LogReaderComponent1_LogFileChanged(object sender, LogFileChangedEventArgs e)
        {
            tslLogFilePath.Text = e.FileName;
            tslLogFilePath.ToolTipText = e.FileName;

            if (chkClearWhenNewFile.Checked)
            {
                txtLog.Clear();
            }

            txtLog.AppendText($"\r\n---------------- Arquivo: {Path.GetFileName(e.FileName)} --------------------\r\n");
        }

        private void chkPlayAlert_CheckedChanged(object sender, EventArgs e)
        {
            txtAlertCondition.Enabled = !chkPlayAlert.Checked;
            logReaderComponent1.EnableAlertEvent = chkPlayAlert.Checked;
        }

        private void txtAlertCondition_TextChanged(object sender, EventArgs e)
        {
            logReaderComponent1.AlertCondition = txtAlertCondition.Text;
        }

        private void logReaderComponent1_AlertConditionOcurred(object sender, EventArgs e)
        {
            PlayAlert();
        }

        private void chkAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (!_suppressAutoScrollChange && chkAutoScroll.Checked)
            {
                txtLog.SelectionStart = txtLog.TextLength;
                txtLog.ScrollToCaret();
            }
        }

        private void btnBrowserRootDirectory_Click(object sender, EventArgs e)
        {
            using var f = new FolderBrowserDialog
            {
                SelectedPath = Directory.Exists(lblRootDirectory.Text) ? lblRootDirectory.Text : string.Empty
            };

            if (f.ShowDialog(this) == DialogResult.OK)
            {
                lblRootDirectory.Text = f.SelectedPath;
                Settings.Default.RootDirectory = f.SelectedPath;
                Settings.Default.Save();

                UpdateDirectoryList();
                StartDirectoryWatcher(f.SelectedPath);
                _currentLogPath = null;
            }
        }

        private async void lstDirectories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelectedIndexChanged)
            {
                return;
            }

            var newPath = (lstDirectories.SelectedItem as LogDirectoryInfo)?.FullPath;
            if (newPath == null || newPath == _currentLogPath)
            {
                return;
            }

            _currentLogPath = newPath;
            await logReaderComponent1.StopListeningAsync();
            btnPauseContinue.Text = "Pausar";
            LoadLog();
        }

        private void btnRefreshDirectories_Click(object sender, EventArgs e)
        {
            UpdateDirectoryList();
        }

        private void lstDirectories_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            int index = lstDirectories.IndexFromPoint(e.Location);
            if (index < 0 || index >= lstDirectories.Items.Count)
            {
                return;
            }

            _suppressSelectedIndexChanged = true;
            try
            {
                if (lstDirectories.SelectedIndex != index)
                {
                    lstDirectories.SelectedIndex = index;
                }

                if (BuildDirectoryContextMenu())
                {
                    ctxMenuDirectories.Show(lstDirectories, e.Location);
                }
            }
            finally
            {
                _suppressSelectedIndexChanged = false;
            }
        }

        private bool BuildDirectoryContextMenu()
        {
            ctxMenuDirectories.Items.Clear();

            if (lstDirectories.SelectedItem is not LogDirectoryInfo dirInfo)
            {
                return false;
            }

            DirectoryServiceMapping mapping;
            using (var db = new LogReaderDbContext())
            {
                mapping = db.DirectoryServiceMappings.FirstOrDefault(m => m.DirectoryPath == dirInfo.FullPath);
            }

            if (mapping == null)
            {
                var registerItem = new ToolStripMenuItem("📋 Registrar Serviço...");
                registerItem.Click += (s, e) => RegisterService(dirInfo);
                ctxMenuDirectories.Items.Add(registerItem);
            }
            else
            {
                try
                {
                    using var sc = new ServiceController(mapping.ServiceName);
                    sc.Refresh();

                    var statusText = sc.Status switch
                    {
                        ServiceControllerStatus.Running => "Em execução",
                        ServiceControllerStatus.Stopped => "Parado",
                        ServiceControllerStatus.Paused => "Pausado",
                        ServiceControllerStatus.StartPending => "Iniciando...",
                        ServiceControllerStatus.StopPending => "Parando...",
                        _ => sc.Status.ToString()
                    };

                    var headerItem = new ToolStripMenuItem($"🔧 {mapping.ServiceDisplayName}")
                    {
                        Enabled = false
                    };
                    ctxMenuDirectories.Items.Add(headerItem);

                    var statusItem = new ToolStripMenuItem($"Status: {statusText}")
                    {
                        Enabled = false
                    };
                    ctxMenuDirectories.Items.Add(statusItem);
                    ctxMenuDirectories.Items.Add(new ToolStripSeparator());

                    if (sc.Status == ServiceControllerStatus.Stopped)
                    {
                        var startItem = new ToolStripMenuItem("▶ Iniciar Serviço");
                        startItem.Click += (s, e) => StartService(mapping.ServiceName, mapping.ServiceDisplayName);
                        ctxMenuDirectories.Items.Add(startItem);
                    }
                    else if (sc.Status == ServiceControllerStatus.Running)
                    {
                        var stopItem = new ToolStripMenuItem("⏹ Parar Serviço");
                        stopItem.Click += (s, e) => StopService(mapping.ServiceName, mapping.ServiceDisplayName);
                        ctxMenuDirectories.Items.Add(stopItem);

                        var restartItem = new ToolStripMenuItem("🔄 Reiniciar Serviço");
                        restartItem.Click += (s, e) => RestartService(mapping.ServiceName, mapping.ServiceDisplayName);
                        ctxMenuDirectories.Items.Add(restartItem);
                    }

                    ctxMenuDirectories.Items.Add(new ToolStripSeparator());

                    var unregisterItem = new ToolStripMenuItem("❌ Remover Associação");
                    unregisterItem.Click += (s, e) => UnregisterService(dirInfo.FullPath);
                    ctxMenuDirectories.Items.Add(unregisterItem);
                }
                catch (Exception ex)
                {
                    var errorItem = new ToolStripMenuItem($"⚠ Erro: {ex.Message}")
                    {
                        Enabled = false
                    };
                    ctxMenuDirectories.Items.Add(errorItem);
                    ctxMenuDirectories.Items.Add(new ToolStripSeparator());

                    var unregisterItem = new ToolStripMenuItem("❌ Remover Associação");
                    unregisterItem.Click += (s, e) => UnregisterService(dirInfo.FullPath);
                    ctxMenuDirectories.Items.Add(unregisterItem);
                }
            }

            return ctxMenuDirectories.Items.Count > 0;
        }

        private void RegisterService(LogDirectoryInfo dirInfo)
        {
            using var form = new FormSelectService
            {
                InitialFilter = dirInfo.Name
            };

            if (form.ShowDialog(this) != DialogResult.OK || string.IsNullOrEmpty(form.SelectedServiceName))
            {
                return;
            }

            using var db = new LogReaderDbContext();
            var existing = db.DirectoryServiceMappings.FirstOrDefault(m => m.DirectoryPath == dirInfo.FullPath);
            if (existing != null)
            {
                existing.ServiceName = form.SelectedServiceName;
                existing.ServiceDisplayName = form.SelectedServiceDisplayName ?? form.SelectedServiceName;
            }
            else
            {
                db.DirectoryServiceMappings.Add(new DirectoryServiceMapping
                {
                    DirectoryPath = dirInfo.FullPath,
                    ServiceName = form.SelectedServiceName,
                    ServiceDisplayName = form.SelectedServiceDisplayName ?? form.SelectedServiceName
                });
            }

            db.SaveChanges();
            MessageBox.Show(this, $"Serviço '{form.SelectedServiceDisplayName}' associado ao diretório '{dirInfo.Name}'.", "Registro concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void StartService(string serviceName, string displayName)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                if (!RunElevatedServiceCommand("start", serviceName))
                {
                    return;
                }

                using var sc = new ServiceController(serviceName);
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erro ao iniciar o serviço '{displayName}':\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void StopService(string serviceName, string displayName)
        {
            if (MessageBox.Show(this, $"Deseja realmente parar o serviço '{displayName}'?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                if (!RunElevatedServiceCommand("stop", serviceName))
                {
                    return;
                }

                using var sc = new ServiceController(serviceName);
                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erro ao parar o serviço '{displayName}':\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void RestartService(string serviceName, string displayName)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using var sc = new ServiceController(serviceName);
                sc.Refresh();

                if (sc.Status == ServiceControllerStatus.Running)
                {
                    if (!RunElevatedServiceCommand("stop", serviceName))
                    {
                        return;
                    }

                    sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
                }

                if (RunElevatedServiceCommand("start", serviceName))
                {
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erro ao reiniciar o serviço '{displayName}':\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private bool RunElevatedServiceCommand(string command, string serviceName)
        {
            try
            {
                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"{command} \"{serviceName}\"",
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                });

                if (process == null)
                {
                    return false;
                }

                process.WaitForExit(30000);
                return process.ExitCode == 0;
            }
            catch (Win32Exception)
            {
                return false;
            }
        }

        private void UnregisterService(string directoryPath)
        {
            if (MessageBox.Show(this, "Deseja remover a associação deste diretório com o serviço?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using var db = new LogReaderDbContext();
            var mapping = db.DirectoryServiceMappings.FirstOrDefault(m => m.DirectoryPath == directoryPath);
            if (mapping != null)
            {
                db.DirectoryServiceMappings.Remove(mapping);
                db.SaveChanges();
            }
        }

        private void TmrServiceStatus_Tick(object sender, EventArgs e)
        {
            if (lstDirectories.SelectedItem is not LogDirectoryInfo dirInfo)
            {
                tslServiceStatus.Text = "";
                return;
            }

            DirectoryServiceMapping mapping;
            using (var db = new LogReaderDbContext())
            {
                mapping = db.DirectoryServiceMappings
                    .AsNoTracking()
                    .FirstOrDefault(m => m.DirectoryPath == dirInfo.FullPath);
            }

            if (mapping == null)
            {
                _lastKnownServiceStatus = null;
                tslServiceStatus.Text = "";
                return;
            }

            try
            {
                using var sc = new ServiceController(mapping.ServiceName);
                sc.Refresh();
                var currentStatus = sc.Status;

                var statusText = currentStatus switch
                {
                    ServiceControllerStatus.Running => "Em execução",
                    ServiceControllerStatus.Stopped => "Parado",
                    ServiceControllerStatus.Paused => "Pausado",
                    ServiceControllerStatus.StartPending => "Iniciando...",
                    ServiceControllerStatus.StopPending => "Parando...",
                    _ => currentStatus.ToString()
                };

                var statusIcon = currentStatus == ServiceControllerStatus.Running ? "🟢" : "🔴";
                tslServiceStatus.Text = $"{statusIcon} {mapping.ServiceDisplayName}: {statusText}";

                if (_lastKnownServiceStatus.HasValue && _lastKnownServiceStatus.Value != currentStatus)
                {
                    var statusLabel = currentStatus switch
                    {
                        ServiceControllerStatus.Running => "[Serviço: Em execução]",
                        ServiceControllerStatus.Stopped => "[Serviço: Parado]",
                        ServiceControllerStatus.Paused => "[Serviço: Pausado]",
                        _ => $"[Serviço: {currentStatus}]"
                    };

                    var basePath = dirInfo.FullPath;
                    Text = $"{basePath} - Log Reader {statusLabel}";
                }

                _lastKnownServiceStatus = currentStatus;
            }
            catch
            {
                _lastKnownServiceStatus = null;
                tslServiceStatus.Text = "⚠ Serviço indisponível";
            }
        }

        private void tslOpenFolder_Click(object sender, EventArgs e)
        {
            var filePath = tslLogFilePath.Text;
            if (!string.IsNullOrEmpty(filePath))
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
                {
                    Process.Start("explorer.exe", directory);
                }
            }
        }

        private void UpdateReadingStatus(Color color, string tooltip)
        {
            tslReadingStatus.ForeColor = color;
            tslReadingStatus.ToolTipText = tooltip;
        }
    }
}
