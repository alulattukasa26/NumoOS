using System;
using System.Drawing;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace NumoOS
{
    public class Desktop
    {
        private readonly Kernel kernel;
        private readonly OsedcConfig config;
        private readonly bool diskMounted;
        private readonly Canvas canvas;
        private readonly Font font;
        private readonly IFileSystem fs;

        private bool startMenuOpen = false;

        List<Window> windows = new List<Window>();
        Window? draggingWindow = null;
        private int dragOffsetX = 0;
        private int dragOffsetY = 0;
        private bool prevLeftButton = false;

        public Desktop(Kernel kernel, OsedcConfig config, IFileSystem fs, bool diskMounted)
        {
            this.kernel = kernel;
            this.config = config;
            this.fs = fs;
            this.diskMounted = diskMounted;
            this.canvas = Canvas.GetFullScreen();
            this.font = PCScreenFont.DefaultFont;


            int w = (int)canvas.Mode.Width;
            int h = (int)canvas.Mode.Height;
            MouseManager.SetScreenSize(w, h);
            MouseManager.SetPosition(w / 2, h / 2);
            windows.Add(new SysInfoWindow(config, 200, 120));
        }

        public bool RunLoop()
        {
            int w = (int)canvas.Mode.Width;
            int h = (int)canvas.Mode.Height;
            int taskBarY = h - 36;

            while (true)
            {
                int mx = Math.Clamp((int)MouseManager.X, 0, w - 1);
                int my = Math.Clamp((int)MouseManager.Y, 0, h - 1);
                bool leftDown = MouseManager.LeftButton;
                bool leftClicked = leftDown && !prevLeftButton;

                if (leftClicked)
                {
                    if (mx >= 4 && mx <= 96 && my >= taskBarY + 4 && my <= h - 4)
                    {
                        startMenuOpen = !startMenuOpen;
                    }
                    else if (startMenuOpen && mx >= 4 && mx <= 180 && my >= taskBarY - 182 && my <= taskBarY)
                    {
                        int relY = my - (taskBarY - 182);
                        if (relY < 36)
                        {
                            // Terminal
                            Canvas.DisableFullScreen();
                            Console.Clear();
                            return true;
                        }
                        else if (relY < 72)
                        {
                            windows.Add(new SysInfoWindow(config, 200, 140));
                            startMenuOpen = false;
                        }
                        else if (relY < 108)
                        {
                            windows.Add(new ExplorerWindow(fs, config, w => windows.Add(w), 300, 180));
                        }
                        else if (relY < 144)
                        {
                            windows.Add(new TerminalWindow(fs, config, 240, 140));
                        }
                        else
                        {
                            Canvas.DisableFullScreen();
                            kernel.Stop();
                        }
                    }
                    else
                    {
                        startMenuOpen = false;

                        for (int i = windows.Count - 1; i >= 0; i--)
                        {
                            Window win = windows[i];
                            if (mx >= win.X && mx <= win.X + win.Width && my >= win.Y && my <= win.Y + win.Height)
                            {
                                windows.RemoveAt(i);
                                windows.Add(win);
                                if (mx >= win.X + win.Width - 26 && my <= win.Y + 24)
                                {
                                    windows.Remove(win);
                                }
                                else if (my <= win.Y + 28)
                                {
                                    draggingWindow = win;
                                    dragOffsetX = mx - win.X;
                                    dragOffsetY = my - win.Y;
                                }
                                else
                                {
                                    win.OnClick(mx - win.X, my - win.Y);
                                }
                                break;
                            }
                        }
                    }
                }

                if (leftDown && draggingWindow != null)
                {
                    draggingWindow.X = Math.Clamp(mx - dragOffsetX, 0, w - draggingWindow.Width);
                    draggingWindow.Y = Math.Clamp(my - dragOffsetY, 0, taskBarY - draggingWindow.Height);
                }
                if (!leftDown) draggingWindow = null;
                prevLeftButton = leftDown;

                while (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (windows.Count > 0)
                    {
                        windows[windows.Count - 1].OnKey(key);
                    }
                }


                DrawDesktop();
                for (int i = 0; i < windows.Count; i++)
                {
                    bool isActive = (i == windows.Count - 1);
                    windows[i].Draw(canvas, font, isActive);
                }
                if (startMenuOpen) DrawStartMenu(taskBarY);
                DrawTaskbar(w, h, taskBarY);
                DrawCursor(mx, my);

                canvas.Display();
            }
        }

        private void DrawDesktop()
        {
            canvas.Clear(Color.FromArgb(20, 35, 65));
            canvas.DrawString("NumoOS v0.9 Desktop Enviroument", font, Color.Cyan, 20, 20);
            canvas.DrawString($"FS: {(config.EnableDiskFS && diskMounted ? "DiskFS (FAT32)" : "RamFS")}", font, Color.LightGray, 20, 42);
        }



        private void DrawStartMenu(int taskBarY)
        {
            int menuY = taskBarY - 182;
            canvas.DrawFilledRectangle(Color.FromArgb(40, 44, 52), 4, menuY, 176, 182);
            canvas.DrawRectangle(Color.Cyan, 4, menuY, 176, 182);

            canvas.DrawString("> Terminal (Shell)", font, Color.White, 14, menuY + 10);
            canvas.DrawLine(Color.Gray, 8, menuY + 36, 174, menuY + 36);
            canvas.DrawString("> System Info", font, Color.White, 14, menuY + 46);
            canvas.DrawLine(Color.Gray, 8, menuY + 72, 174, menuY + 72);
            canvas.DrawString("> File Explorer", font, Color.Cyan, 14, menuY + 82);
            canvas.DrawLine(Color.Gray, 8, menuY + 108, 174, menuY + 108);
            canvas.DrawString("> GUI Terminal", font, Color.Lime, 14, menuY + 118);
            canvas.DrawLine(Color.Gray, 8, menuY + 144, 174, menuY + 144);
            canvas.DrawString("> Shutdown", font, Color.Salmon, 14, menuY + 154);
        }

        private void DrawTaskbar(int w, int h, int taskBarY)
        {
            canvas.DrawFilledRectangle(Color.FromArgb(25, 28, 34), 0, taskBarY, w, 36);
            canvas.DrawLine(Color.Cyan, 0, taskBarY, w, taskBarY);

            canvas.DrawFilledRectangle(startMenuOpen ? Color.Cyan : Color.Teal, 4, taskBarY + 4, 92, 28);
            canvas.DrawString("NUMO", font, Color.Black, 32, taskBarY + 10);

            string time = DateTime.Now.ToString("HH:mm:ss");
            canvas.DrawString(time, font, Color.White, w - 80, taskBarY + 10);
        }

        private void DrawCursor(int x, int y)
        {
            for (int row = 0; row < 14; row++)
            {
                int width = row < 10 ? row + 1 : 14 - row;
                canvas.DrawLine(Color.Black, x, y + row, x + width + 1, y + row);
                if (width > 1)
                    canvas.DrawLine(Color.White, x + 1, y + row, x + width, y + row);
            }
        }
    }

    public class SysInfoWindow : Window
    {
        private readonly OsedcConfig config;
        public SysInfoWindow (OsedcConfig config, int x, int y) : base("System & OSEDC Status", x, y, 480, 210)
        {
            this.config = config;
        }
        protected override void DrawContent(Canvas canvas, Font font)
        {
            canvas.DrawString("OS: NumoOS v0.9", font, Color.Cyan, X + 14, Y + 42);
            canvas.DrawString($"DiskFS (FAT32): {(config.EnableDiskFS ? "ENABLED" : "DISABLED")}", font, Color.White, X + 14, Y + 68);
            canvas.DrawString($"NumoASM Engine: {(config.EnableNumoASM ? "ENABLED" : "DISABLED")}", font, Color.White, X + 14, Y + 90);
            canvas.DrawString($"System Utils  : {(config.EnableUtils ? "ENABLED" : "DISABLED")}", font, Color.White, X + 14, Y + 114);
        }
    }
}
