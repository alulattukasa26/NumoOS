using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Cosmos.Kernel.System.Input;

namespace NumoOS
{
    public class OsedcConfig
    {
        public bool EnableDiskFS { get; set; } = true;
        public bool EnableNumoASM { get; set; } = true;
        public bool EnableUtils { get; set; } = true;
        public bool EnableGUI { get; set; } = true;
        public int DefaultRing { get; set; } = 0; // 0-root, 1-admin, 2-student
        
        public void Save(string path)
        {
            string data =
                $"EnableDiskFS={EnableDiskFS}\n" +
                $"EnableNumoASM={EnableNumoASM}\n" +
                $"EnableUtils={EnableUtils}\n" +
                $"DefaultRing={DefaultRing}" +
                $"EnableGUI={EnableGUI}";
                
            File.WriteAllText(path, data);
        }

        public void Load(string path)
        {
            if (!File.Exists(path)) return;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] parts = line.Split('=', 2);
                if (parts.Length != 2) continue;

                string key = parts[0].Trim();
                string val = parts[1].Trim();

                if (key == "EnableDiskFS" && bool.TryParse(val, out bool d)) EnableDiskFS = d;
                else if (key == "EnableNumoASM" && bool.TryParse(val, out bool a)) EnableNumoASM = a;
                else if (key == "EnableUtils" && bool.TryParse(val, out bool u)) EnableUtils = u;
                else if (key == "DefaultRing" && int.TryParse(val, out int r)) DefaultRing = r;
                else if (key == "EnableGUI" && bool.TryParse(val, out bool g)) EnableGUI = g;
            }
        }

        
    }
}
