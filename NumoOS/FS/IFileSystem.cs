using System;
using System.Collections.Generic;
using System.Text;

namespace NumoOS
{
    public interface IFileSystem
    {
        bool Exists(string name);
        string? ReadFile(string name);
        void WriteFile(string name, string content);
        void AppendFile(string name, string line);
        bool CopyFile(string src, string dst);
        bool MoveFile(string src, string dst);
        bool DeleteFile(string name);
        IEnumerable<string> ListFiles();
    }
}
