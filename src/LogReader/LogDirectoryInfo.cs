using System.IO;

namespace LogReader
{
    internal sealed class LogDirectoryInfo(string fullPath)
    {
        public string FullPath { get; } = fullPath;

        public string Name => new DirectoryInfo(FullPath).Name;

        public override string ToString()
        {
            return Name;
        }
    }
}
