using System;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.Kernel.System;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis.CSharp.Syntax;



namespace NumoOS
{
    public class Shell
    {
        

        private readonly Kernel kernel;
        private readonly IFileSystem fs;
        private readonly OsedcConfig config;
        private ConsoleColor themeColor = ConsoleColor.White;
        private int protectionring = 0;
        public Shell(Kernel kernel, OsedcConfig config, bool diskMounted)
        {
            this.kernel = kernel;
            this.config = config;
            this.protectionring = config.DefaultRing;

            this.fs = (config.EnableDiskFS && diskMounted) ? new DiskFS() : new RamFS();
        }

        public void Execute(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;
            string[] parts = input.Trim().Split(' ', 2);
            string cmd = parts[0].ToLower();
            string arg = parts.Length > 1 ? parts[1] : "";

            switch (cmd)
            {
                // Default Commands
                case "help":
                    var helpLines = new List<string>
                    {
                        "Basic Commands:",
                        "  help                     - show this commands",
                        "  clear                    - clear the screen",
                        "  sysinfo                  - show system and RAM info",
                        "  halt                     - shutdown the system",
                        "  echo <text>              - print text to console",
                        "  safetyring               - show the protection ring level",
                        "  whoami                   - show current user role",
                        "  su <root|admin|student>  - switch user role",
                        "  calc <num1> <op> <num2>  - calculate two numbers",
                        "  color <name>             - change the console color",
                        "  time                     - show system time",
                        "  panic                    - kernel panic",
                        "  gui                      - open graphical desktop",
                        "Commands for working with files:",
                        "  run <filename>           - run file with .nm extension",
                        "  ls                       - list files on disk",
                        "  cat <filename>           - read file (paged)",
                        "  touch <filename>         - create empty file",
                        "  write <file> <text>      - write text to a file",
                        "  append <file> <text>     - append text to file",
                        "  rm <filename>            - delete file",
                        "  cp <src> <dst>           - copy file",
                        "  mv <src> <dst>           - move or rename file",
                        "  edit <filename>          - line-by-line file editor",
                        "Other embedded projects:",
                        "  numoasm                  - start NumoAssembly"
                    };
                    PrintPaged(helpLines, ConsoleColor.Green);
                    break;


                case "clear":
                    Console.Clear();
                    break;


                case "echo":
                    Console.WriteLine(arg);
                    break;

                case "sysinfo":
                    Console.WriteLine("  _   _                         ___  ____  \r\n\r\n | \\ | |_   _ _ __ ___   ___   / _ \\/ ___| \r\n |  \\| | | | | '_ ` _ \\ / _ \\ | | | \\___ \\ \r\n | |\\  | |_| | | | | | | (_) || |_| |___) |\r\n |_| \\_|\\__,_|_| |_| |_|\\___/  \\___/|____/ \r\n ------------------------------------------\r\n");

                    var mem = GC.GetGCMemoryInfo();
                    long freeMB = (mem.TotalAvailableMemoryBytes - mem.HeapSizeBytes) / (1024 * 1024);
                    long totalMB = mem.TotalAvailableMemoryBytes / (1024 * 1024);

                    Console.WriteLine("OS: v0.6.1");
                    Console.WriteLine("Kernel: Cosmos Gen3");
                    Console.WriteLine($"FS Mode: {(fs is DiskFS ? "DiskFS (FAT32)" : "RamFS (Memory)")}");
                    Console.WriteLine($"Arch: {RuntimeInformation.ProcessArchitecture}");
                    Console.WriteLine($"Uptime: {Environment.TickCount64 / 1000} sec");
                    Console.WriteLine($"RAM: {freeMB} MB free / {totalMB} MB total");
                    break;

                // System utils:
                case "safetyring":
                    if (protectionring == 0)
                    {
                        Console.WriteLine($"Ring 0 - Kernel Mode: Full unrestricted access.");
                    }
                    else if (protectionring == 1)
                    {
                        Console.WriteLine($"Ring 1 - Kernel Mode: Admin/Root");
                    }
                    
                    break;

                case "time":
                    if (!config.EnableUtils)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[OSEDC] Component 'System Utilities' is disabled in setup.");
                        Console.ForegroundColor = this.themeColor;
                        break;
                    }


                    Console.WriteLine($"System Time: {DateTime.Now}");
                    break;

                case "color":
                    if (!config.EnableUtils)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[OSEDC] Component 'System Utilities' is disabled in setup.");
                        Console.ForegroundColor = this.themeColor;
                        break;
                    }


                    switch (arg.Trim().ToLower())
                    {
                        case "green": themeColor = ConsoleColor.Green; break;
                        case "cyan": themeColor = ConsoleColor.Cyan; break;
                        case "yellow": themeColor = ConsoleColor.Yellow; break;
                        case "white": themeColor = ConsoleColor.White; break;
                        default:
                            Console.WriteLine("Usage: color <green|cyan|yellow|white>");
                            break;
                    }
                    Console.ForegroundColor = this.themeColor;
                    break;

                case "calc":
                    if (!config.EnableUtils)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[OSEDC] Component 'System Utilities' is disabled in setup.");
                        Console.ForegroundColor = this.themeColor;
                        break;
                    }


                    string[] Cparts = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (Cparts.Length == 3)
                    {
                        if (!double.TryParse(Cparts[0], out double a) || !double.TryParse(Cparts[2], out double b))
                        {
                            Console.WriteLine("Invalid numbers! Usage: calc <num1> <+|-|*|/> <num2>");
                            break;
                        }

                        if (Cparts[1] == "+")
                        {
                            double res = a + b;
                            Console.WriteLine(res);
                        }
                        else if (Cparts[1] == "-")
                        {
                            double res = a - b;
                            Console.WriteLine(res);
                        }
                        else if (Cparts[1] == "*")
                        {
                            double res = a * b;
                            Console.WriteLine(res);
                        }
                        else if (Cparts[1] == "/")
                        {
                            if (b == 0)
                            {
                                break;
                            }
                            else
                            {
                                double res = a / b;
                                Console.WriteLine(res);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Usage: calc <num1> <+|-|*|/> <num2>");
                    }
                    break;

                case "panic":
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("=== KERNEL PANIC (RING 0)");
                    Console.ForegroundColor = themeColor;
                    kernel.Stop();
                    break;

                case "whoami":
                    if (this.protectionring == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Root _ Ring 0 - System Creator");
                    }
                    else if (this.protectionring == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Admin _ Ring 1 - Administrator");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Student _ Ring 3 - Standard User");
                    }
                    Console.ForegroundColor = this.themeColor;
                    break;

                case "su":
                    switch (arg.Trim().ToLower())
                    {
                        case "root":
                            this.protectionring = 0;
                            Console.WriteLine("Switched to Root.");
                            break;
                        case "admin":
                            this.protectionring = 1;
                            Console.WriteLine("Switched to Admin.");
                            break;
                        case "student":
                            this.protectionring = 3;
                            Console.WriteLine("Switched to Student.");
                            break;
                        default:
                            Console.WriteLine("Usage: su <root|admin|student>");
                            break;
                    }
                    break;

                case "gui":
                    var desktop = new Desktop(this.kernel, this.config, this.fs, this.fs is DiskFS);
                    desktop.RunLoop();
                    break;

                // NumoASM starts:
                case "numoasm":
                    if (!config.EnableNumoASM)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[OSEDC] Component 'NumoASM' is disabled in setup.");
                        Console.ForegroundColor = this.themeColor;
                        break;
                    }

                    StartNumoASM();
                    break;

                // Work with files:
                case "run":
                    if (!config.EnableNumoASM)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[OSEDC] Component 'NumoASM' is disabled in setup.");
                        Console.ForegroundColor = this.themeColor;
                        break;
                    }

                    if (string.IsNullOrWhiteSpace(arg))
                    {
                        Console.WriteLine("Usage: run <filename>");
                        break;
                    }

                    string? code = fs.ReadFile(arg);
                    if (code == null)
                    {
                        Console.WriteLine($"File '{arg}' not found");
                        break;
                    }

                    var cpu = new NumoCore();
                    ushort addr = 0;

                    try
                    {
                        foreach (string line in code.Split('\n'))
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
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ASM Error] {ex.Message}");
                    }
                    break;

                case "ls":
                    foreach (string file in fs.ListFiles())
                    {
                        Console.WriteLine($" {file}");
                    }
                    break;

                case "cat":
                    if (string.IsNullOrWhiteSpace(arg))
                    {
                        Console.WriteLine("Usage: cat <filename>");
                        break;
                    }
                    string? content = fs.ReadFile(arg);

                    if (content != null)
                    {
                        Console.WriteLine(content);
                    }
                    else
                    {
                        Console.WriteLine($"file '{arg}' not found");
                    }

                    break;

                case "touch":
                    if (!string.IsNullOrWhiteSpace(arg))
                    {
                        fs.WriteFile(arg, "");
                        Console.WriteLine($"File: '{arg}' has been created");
                    }
                    else
                    {
                        Console.WriteLine("Usage: touch <filename>");
                    }
                    break;

                case "write":
                    string[] writeArgs = arg.Split(' ', 2);
                    if (writeArgs.Length < 2)
                    {
                        Console.WriteLine("Usage: write <filename> <content>");
                        break;
                    }
                    fs.WriteFile(writeArgs[0], writeArgs[1]);
                    break;

                case "rm":
                    if (fs.DeleteFile(arg))
                    {
                        Console.WriteLine("Deleted.");
                    }
                    else
                    {
                        Console.WriteLine("File not found");
                    }
                    break;
                case "append":
                    string[] appArgs = arg.Split(" ", 2);

                    if (appArgs.Length < 2)
                    {
                        Console.WriteLine("Usage: append <filename> <line>");
                        break;
                    }
                    fs.AppendFile(appArgs[0], appArgs[1]);

                    break;
                case "cp":
                    string[] cpArgs = arg.Split(" ", 2);
                    if (cpArgs.Length != 2)
                    {
                        Console.WriteLine("Usage: cp <source> <destination>");
                        break;
                    }
                    if (fs.CopyFile(cpArgs[0], cpArgs[1]))
                    {
                        Console.WriteLine($"copied '{cpArgs[0]}' to {cpArgs[1]}");
                    }
                    else
                    {
                        Console.WriteLine($"File '{cpArgs}' not found.");
                    }
                    break;

                case "mv":
                    string[] mvArgs = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (mvArgs.Length != 2)
                    {
                        Console.WriteLine("Usage: mv <oldname> <newname>");
                        break;
                    }
                    if (fs.MoveFile(mvArgs[0], mvArgs[1]))
                    {
                        Console.WriteLine($"moved '{mvArgs[0]}' to {mvArgs[1]}.");
                    }
                    else
                    {
                        Console.WriteLine($"File {mvArgs[0]} not found.");
                    }
                    break;

                case "edit":
                    if (string.IsNullOrWhiteSpace(arg))
                    {
                        Console.WriteLine("Usage: edit <filename>");
                        break;
                    }
                    EditFile(arg.Trim());
                    break;
                // system commands:
                // halting the system:
                case "halt":
                    Console.WriteLine("Halting...");
                    kernel.Stop();
                    break;
                
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\"{input}\" is not a command");
                    Console.ForegroundColor = this.themeColor;
                    break;
            }
        }

        private void StartNumoASM()
        {
            var cpu = new NumoCore();
            Console.WriteLine("NumoASM mode has been loaded...");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("NumoASM>> ");
                Console.ForegroundColor = ConsoleColor.White;

                string? line = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(line)) { continue; }
                string cmd = line.Trim().ToLower();

                if (cmd == "exit") { break; }

                if (cmd == "regs")
                {
                    for (int i = 0;  i < cpu.Regs.Length; i++)
                    {
                        Console.Write($"R{i}: {cpu.Regs[i]} | ");
                    }
                    Console.WriteLine();
                    for (int i = 0; i < cpu.WRegs.Length; i++)
                    {
                        Console.Write($"W{i}: {cpu.WRegs[i]} | ");
                    }
                    Console.WriteLine();
                    Console.WriteLine($"PC: 0x{cpu.PC:X}");
                    continue;
                }
                if (cmd == "commands")
                {
                    Console.WriteLine("LOAD");
                    Console.WriteLine("OUT");
                    Console.WriteLine("OUTPUT");
                    Console.WriteLine("ADD");
                    Console.WriteLine("SUB");
                    Console.WriteLine("MUL");
                    Console.WriteLine("XCHG");
                    Console.WriteLine("STORE");
                    Console.WriteLine("FETCH");
                    Console.WriteLine("IN");
                    Console.WriteLine("CMP");
                    Console.WriteLine("JMP");
                    Console.WriteLine("JE");
                    Console.WriteLine("JNE");
                    Console.WriteLine("HALT");
                    continue;
                }
                try
                {
                    var instructions = NumoAssembler.ParseLine(line);
                    if (instructions != null)
                    {
                        foreach (ushort instr in instructions)
                        {
                            cpu.WriteWord(cpu.PC, instr);
                            cpu.Step();
                        }
                        Console.WriteLine();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ASM Error] {ex.Message}");
                }

            }
        }

        private void EditFile(string filename)
        {
            var lines = new List<string>();
            Console.WriteLine($"Editing '{filename}'. Type ':save' to save & exit, or ':exit' to cancel.");

            int lineNum = 1;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{lineNum}>");
                Console.ForegroundColor = this.themeColor;

                string? line = Console.ReadLine();
                if (line == null) continue;

                if (line.Trim().ToLower() == ":save")
                {
                    fs.WriteFile(filename, string.Join("\n", lines));
                    Console.WriteLine($"Saved {filename} ({lines.Count} lines)");
                    break;
                }
                if (line.Trim().ToLower() == ":exit")
                {
                    Console.WriteLine("Edit cancelled.");
                    break;
                }
                lines.Add(line);
                lineNum++;
            }
        }
        private void PrintPaged(List<string> lines, ConsoleColor color = ConsoleColor.Green)
        {
            int pageSize = 20; // Сколько строк влезает на один экран консоли
            Console.ForegroundColor = color;

            for (int i = 0; i < lines.Count; i++)
            {
                Console.WriteLine(lines[i]);

                // Каждые 20 строк (если текст ещё не закончился) делаем паузу
                if ((i + 1) % pageSize == 0 && i + 1 < lines.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("-- More -- [Space/Enter: next | Q: quit]");
                    var key = Console.ReadKey(true).Key;
                    // Стираем строку подсказки "-- More --"
                    Console.Write("\r                                        \r");
                    Console.ForegroundColor = color;

                    if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
                        break;
                }
            }

            Console.ForegroundColor = this.themeColor;
        }

    }
}