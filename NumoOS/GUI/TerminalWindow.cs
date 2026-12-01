using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace NumoOS
{
    public class TerminalWindow : Window
    {
        private readonly IFileSystem fs;
        private readonly OsedcConfig config;

        private readonly List<string> lines = new List<string>() { "NumoOS v0.9 GUI Terminal", "Type 'help' for commands."};
        private string input = "";

        public TerminalWindow(IFileSystem fs, OsedcConfig config, int x, int y) : base("NumoOS GUI Terminal", x, y, 560, 320)
        {
            this.fs = fs;
            this.config = config;
        }

        public override void OnKey(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Enter)
            {
                lines.Add($"NumoOS>> {input}");

                if (!string.IsNullOrWhiteSpace(input))
                {
                    RunCommand(input.Trim());
                }

                input = "";
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (input.Length > 0)
                {
                    input = input.Substring(0, input.Length - 1);
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                input += key.KeyChar;
            }
        }
        public void RunCommand(string cmdLine)
        {
            string[] parts = cmdLine.Split(' ', 2);
            string cmd = parts[0].ToLower();
            string arg = parts.Length > 1 ? parts[1].Trim() : "";
            
            switch (cmd)
            {
                case "ls":
                    foreach (string file in fs.ListFiles())
                    {
                        lines.Add($"  {file}");
                    }
                    break;
                case "clear":
                    lines.Clear();
                    break;
                case "help":
                    lines.Add("Commands: help, clear, ls, cat <f>");
                    lines.Add("touch <f>, write <f> <txt>, rm <f>");
                    lines.Add("sysinfo, run <f.nm>");
                    break;
                case "sysinfo":
                    lines.Add($"NumoOS v0.9 | FS: {(fs is DiskFS ? "DiskFS (FAT32)" : "RamFS")}");
                    break;
                case "touch":
                    if (!string.IsNullOrWhiteSpace(arg))
                    {
                        fs.WriteFile(arg, "");
                        lines.Add($"Created: {arg}");
                        break;
                    }
                    else
                    {
                        lines.Add("Usage: touch <filename>");
                    }
                    break;

                case "write":
                    string[] wParts = arg.Split(' ', 2);
                    if (wParts.Length < 2)
                    {
                        lines.Add("Usage: write <filename> <content>");
                        break;
                    }
                    fs.WriteFile(wParts[0], wParts[1]);
                    break;
                case "cat":
                    string? text = fs.ReadFile(arg);
                    if (text != null)
                    {
                        string[] content = text.Split("\n");
                        foreach (string line in content)
                        {
                            lines.Add(line);
                        }
                    }
                    else
                    {
                        lines.Add("File not found!");
                    }
                    break;
                case "rm":
                    if (!string.IsNullOrWhiteSpace(arg))
                    {
                        fs.DeleteFile(arg);
                        lines.Add($"deleted {arg}");
                    }
                    else
                    {
                        lines.Add("File not found!");
                    }
                    break;
                case "run":
                    if (!config.EnableNumoASM)
                    {
                        lines.Add("[OSEDC] NumoASM is disabled in OSEDC menu");
                        break;
                    }
                    string? code = fs.ReadFile(arg);

                    if (code == null) { lines.Add("File not found!"); break; }

                    var cpu = new NumoCore();
                    ushort addr = 0;
                    try
                    {
                        foreach (string line in code.Split("\n"))
                        {
                            var instructions = NumoAssembler.ParseLine(line);
                            if (instructions != null)
                            {
                                foreach (ushort instr in instructions)
                                {
                                    cpu.WriteWord(addr, instr);
                                    addr += 2;
                                }
                            }
                        }
                        cpu.Run();
                        foreach (string l in cpu.Output.Split('\n')) lines.Add(l);
                    }
                    catch (Exception ex)
                    {
                        lines.Add($"[ASM Error]: \n{ex.Message}");
                    }
                    break;
                case "mv":
                    string[] mParts = arg.Split(' ', 2);
                    if (mParts.Length < 2)
                    {
                        lines.Add("Usage: mv <old> <new>");
                        break;
                    }
                    string? mcontent = fs.ReadFile(mParts[0]);
                    if (mcontent == null)
                    {
                        lines.Add("File not found!");
                        break;
                    }
                    else
                    {
                        fs.WriteFile(mParts[1], mcontent);
                        fs.DeleteFile(mParts[0]);
                        lines.Add($"Renamed: '{mParts[0]}' >> '{mParts[1]}'");
                    }
                    break;
                case "cp":
                    string[] cParts = arg.Split(' ', 2);
                    if (cParts.Length < 2)
                    {
                        lines.Add("Usage: cp <source> <destinantion>");
                        break;
                    }
                    string? cContent = fs.ReadFile(cParts[0]);
                    if (cContent == null)
                    {
                        lines.Add("File not found!");
                        break;
                    }
                    else
                    {
                        fs.WriteFile(cParts[1], cContent);
                    }
                    break;
                case "append":
                    string[] aParts = arg.Split(' ', 2);
                    if (aParts.Length < 2)
                    {
                        lines.Add("Usage: append <filename> <newText>");
                        break;
                    }
                    string oldText = fs.ReadFile(aParts[0]) ?? "";
                    fs.WriteFile(aParts[0], oldText + "\n" + aParts[1]);
                    lines.Add("Appended Successfully");
                    break;
                case "echo":
                    lines.Add(arg);
                    break;
                case "time":
                    lines.Add($"Time: {DateTime.Now::HH::mm::ss}");
                    lines.Add($"Data: {DateTime.Today::yy::dd::MM}");
                    break;
                default: lines.Add($"Unknown command: {cmd}"); break;
            }
        }
        protected override void DrawContent(Canvas canvas, Font font)
        {
            canvas.DrawFilledRectangle(Color.FromArgb(18, 22, 28), X + 2, Y + 28, Width - 4, Height - 30);

            int maxLines = (Height - 60) / 20;
            int start = Math.Max(0, lines.Count - maxLines);
            int drawY = Y + 36;

            for (int i = start; i < lines.Count; i++)
            {
                canvas.DrawString(lines[i], font, Color.LightGray, X + 10, drawY);
                drawY += 20;
            }
            
            canvas.DrawString($"NUMO>> {input}_", font, Color.Lime, X + 10, drawY);
        }

    }
}
