using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Threading;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.HAL.DriverKit.Interrupts;


namespace NumoOS
{
    public class OsedcMenu
    {
        private readonly Canvas canvas;
        private readonly Font font;
        private readonly OsedcConfig config;
        private readonly string configPath;

        public OsedcMenu(OsedcConfig config, string configPath)
        {
            this.config = config;
            this.configPath = configPath;
            this.canvas = Canvas.GetFullScreen();
            this.font = PCScreenFont.DefaultFont;
        }
        public void RunBootSequence()
        {
            bool enterSetup = false;
            for (int i = 0; i <= 20; i++)
            {
                DrawBootSplash(i * 5);
                Thread.Sleep(100);

                while (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.F2 || key == ConsoleKey.Delete)
                    {
                        enterSetup = true;
                        break;
                    }
                }
                if (enterSetup) break;


            }
            if (enterSetup)
            {
                RunSetupLoop();
            }

            Canvas.DisableFullScreen();
            Console.Clear();
        }

        private void DrawBootSplash(int percent)
        {
            canvas.Clear(Color.Black);
            int w = (int)canvas.Mode.Width;
            int h = (int)canvas.Mode.Height;

            int cx = w / 2;
            int cy = h / 2;

            canvas.DrawString("NumoOS v0.5", font, Color.Cyan, cx - 44, cy - 60);
            canvas.DrawString("Kernel: Cosmos Gen3 | Arch: x64", font, Color.Gray, cx - 124, cy - 35);

            int barW = 300;
            int barH = 18;
            canvas.DrawRectangle(Color.White, cx - barW / 2, cy, barW, barH);
            int fillW = (barW - 4) * percent / 100;
            if (fillW > 0)
            {
                canvas.DrawFilledRectangle(Color.Cyan, cx - barW / 2 + 2, cy + 2, fillW, barH - 4);
            }
            
            canvas.DrawString("Press [F2] or [DEL] to enter OSEDC Setup...", font, Color.Yellow, cx - 168, cy + 40);
            canvas.Display();   
        }   

        private void RunSetupLoop()
        {
            int selected = 0;
            const int totalItems = 5;

            while (true)
            {
                DrawMenu(selected);
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selected = (selected - 1 + totalItems) % totalItems;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected = (selected + 1) % totalItems;
                }
                else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
                {
                    ToggleOption(selected);
                }
                else if (key == ConsoleKey.F10)
                {
                    config.Save(configPath);
                }
                else if (key == ConsoleKey.Escape)
                {
                    break;
                }
            }
        }

        private void ToggleOption(int index)
        {
            switch (index)
            {
                case 0: config.EnableDiskFS = !config.EnableDiskFS; break;
                case 1: config.EnableNumoASM = !config.EnableNumoASM; break;
                case 2: config.EnableUtils = !config.EnableUtils; break;
                case 3:
                    config.DefaultRing = config.DefaultRing == 0 ? 1 : (config.DefaultRing == 1 ? 3 : 0);
                    break;
                case 4: config.EnableGUI = !config.EnableGUI; break;
            }
        }

        private void DrawMenu(int selected)
        {
            canvas.Clear(Color.DarkBlue);
            int w = (int)canvas.Mode.Width;
            int h = (int)canvas.Mode.Height;

            canvas.DrawFilledRectangle(Color.LightGray, 0, 0, w, 32);
            canvas.DrawString("OSEDC V1.0 - Open System for enabling and disabling components", font, Color.Black, 20, 8);

            canvas.DrawRectangle(Color.White, 20, 48, w - 40, h - 96);

            string ringName = config.DefaultRing == 0 ? "Ring 0 (Root)" : (config.DefaultRing == 1 ? "Ring 1 (Admin)" : "Ring 3 (Student)");

            string[] items =
            {
                $"1. Disk File System (FAT32)  : {(config.EnableDiskFS ? "[ENABLED]" : "[DISABLED]")}",
                $"2. NumoASM Engine & Runner   : {(config.EnableNumoASM ? "[ENABLED]" : "[DISABLED]")}",
                $"3. System Utilities (calc..) : {(config.EnableUtils ? "[ENABLED]" : "[DISABLED]")}",
                $"4. Default Protection Ring   : [{ringName}]",
                $"5. Graphical Desktop (GUI)   : {(config.EnableGUI ? "[ENABLED]" : "[DISABLED]")}"
            };

            for (int i = 0; i < items.Length; i++)
            {
                int y = 80 + i * 35;
                if (i == selected)
                {
                    canvas.DrawFilledRectangle(Color.Cyan, 36, y - 4, w - 72, 24);
                    canvas.DrawString("> " + items[i], font, Color.Black, 44, y);
                }
                else
                {
                    canvas.DrawString("  " + items[i], font, Color.White, 44, y);
                }
            }
            canvas.DrawFilledRectangle(Color.LightGray, 0, h - 32, w, 32);
            canvas.DrawString("[up/down] Select  [enter/space] Toggle  [F10] Save & Boot  [ESC] Exit", font, Color.Black, 20, h - 24);
            canvas.Display();
        }
    }
}
