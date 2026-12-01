using System.Collections.Generic;

namespace NumoOS
{
    public class RamFS : IFileSystem
    {
        
        private Dictionary<string, string> files = new Dictionary<string, string>();

        public RamFS()
        {
            // Сразу создадим пару стартовых файлов при включении ОС
            files["readme.txt"] = "Welcome to NumoOS v0.2 RAM File System!";
            files["loop.nm"] = "LOAD R0, 0\nLOAD R1, 1\nLOAD R2, 5\nADD R0, R1\nOUTPUT R0\nCMP R0, R2\nJNE 0x06\nHALT";
        }

        public IEnumerable<string> ListFiles()
        {
            return files.Keys;
        }
        public bool Exists(string name)
        {
            return files.ContainsKey(name);        
        }
        public string? ReadFile(string name)
        {
            if (files.ContainsKey(name)) {
                return files[name];
            }
            else
            {
                return null;
            }
        }
        public void WriteFile(string name, string content)
        {
            files[name] = content;
        }
        public bool DeleteFile(string name)
        {
            return files.Remove(name);
        }

        public void AppendFile(string name, string line)
        {
            if (files.ContainsKey(name))
            {
                files[name] = string.IsNullOrEmpty(files[name]) ? line : files[name] + "\n" + line;
            }
            else
            {
                files[name] = line;
            }
        }

        public bool CopyFile(string src, string dst)
        {
            if (!files.ContainsKey(src)) return false;
            files[dst] = files[src];
            return true;
        }

        public bool MoveFile(string src, string dst)
        {
            if (!CopyFile(src, dst)) return false;
            return DeleteFile(src);
        }

    }
}
