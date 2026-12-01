using System;
using System.Collections.Generic;
using System.IO;

namespace NumoOS
{
    public class DiskFS : IFileSystem
    {
        private readonly string root = "/disk/";

        public bool Exists(string name) => File.Exists(root + name);

        public string? ReadFile(string name)
        {
            if (!Exists(name)) return null;
            return File.ReadAllText(root + name);
        }

        public void WriteFile(string name, string content)
        {
            File.WriteAllText(root + name, content);
        }

        public void AppendFile(string name, string line)
        {
            if (Exists(name))
            {
                string current = File.ReadAllText(root + name);
                File.WriteAllText(root + name, string.IsNullOrEmpty(current) ? line : current + "\n" + line);
            }
            else
            {
                File.WriteAllText(root + name, line);
            }
        }

        public bool CopyFile(string src, string dst)
        {
            if (!Exists(src)) return false;
            File.Copy(root + src, root + dst, true);
            return true;
        }

        public bool MoveFile(string src, string dst)
        {
            if (!CopyFile(src, dst)) return false;
            return DeleteFile(src);
        }

        public bool DeleteFile(string name)
        {
            if (!Exists(name)) return false;
            File.Delete(root + name);
            return true;
        }

        public IEnumerable<string> ListFiles()
        {
            if (!Directory.Exists(root)) yield break;
            foreach (string file in Directory.GetFiles(root))
            {
                yield return Path.GetFileName(file);
            }
        }
    }
}
