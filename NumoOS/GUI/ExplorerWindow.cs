using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System.Linq;

namespace NumoOS
{
    public class ExplorerWindow : Window
    {
        private readonly IFileSystem fs;
        private readonly OsedcConfig config;
        private readonly List<string> files = new List<string>();
        private int selectedIndex = -1;
        private string previewText = "Click a file to preview...";
        private readonly Action<Window> openWindow;


        public ExplorerWindow(IFileSystem fs, OsedcConfig config, Action<Window> openWindow,int x, int y) : base("File Explorer (/disk)", x, y, 640, 340)
        {
            this.config = config;
            this.fs = fs;
            this.openWindow = openWindow;
            RefreshFiles();
        }

        public void RefreshFiles()
        {
            files.Clear();
            foreach (var f in fs.ListFiles())
            {
                files.Add(f);
            }
            if (selectedIndex >= files.Count) selectedIndex = -1;
        }

        protected override void DrawContent(Canvas canvas, Font font)
        {
            int contentY = Y + 30;

            canvas.DrawFilledRectangle(Color.LightGray, X + 2, contentY, 86, 24);
            canvas.DrawFilledRectangle(Color.Teal, X + 8, contentY + 2, 76, 20);
            canvas.DrawString("Refresh", font, Color.White, X + 8, contentY + 4);
            canvas.DrawFilledRectangle(Color.RoyalBlue, X + 156, contentY + 2, 64, 20);
            canvas.DrawString("Edit", font, Color.White, X + 174, contentY + 4);
            canvas.DrawFilledRectangle(Color.ForestGreen, X + 92, contentY + 2, 64, 20);
            canvas.DrawString("Run", font, Color.White, X + 102, contentY + 4);
            canvas.DrawString($"Files: {files.Count}", font, Color.Black, X + 250, contentY + 4);

            int bodyY = contentY + 26;
            int listW = 260;

            canvas.DrawFilledRectangle(Color.White, X + 6, bodyY, listW, Height - 64);
            canvas.DrawRectangle(Color.Gray, X + 6, bodyY, listW, Height - 64);

            for (int i = 0; i < files.Count && i < 8; i++)
            {
                int itemY = bodyY + 4 + i * 22;
                bool isSel = (i == selectedIndex);
                if (isSel)
                {
                    canvas.DrawFilledRectangle(Color.DodgerBlue, X + 8, itemY - 2, listW - 4, 20);
                }

                string tag = files[i].EndsWith(".nm") ? "[NM]" : "[TXT]";
                Color tagColor = isSel ? Color.Yellow : (files[i].EndsWith(".nm") ? Color.Blue : Color.DarkSlateGray);
                Color nameColor = isSel ? Color.White : Color.Black;

                canvas.DrawString(tag, font, tagColor, X + 12, itemY);
                canvas.DrawString(files[i], font, nameColor, X + 54, itemY);
            }

            int prevX = X + listW + 12;
            int prevW = Width - listW - 18;
            canvas.DrawFilledRectangle(Color.FromArgb(245, 245, 250), prevX, bodyY, prevW, Height - 64);
            canvas.DrawRectangle(Color.Gray, prevX, bodyY, prevW, Height - 64);

            string[] lines = previewText.Split('\n');
            for (int i = 0; i < lines.Length && i < 9; i++)
            {
                string line = lines[i].Length > 28 ? lines[i].Substring(0, 28) : lines[i];
                canvas.DrawString(line, font, Color.Black, prevX + 6, bodyY + 6 + i * 18);
            }
        }

        public override void OnClick(int localX, int localY)
        {

            if (localY >= 32 && localY <= 52 && localX >= 8 && localX <= 94)
            {
                RefreshFiles();
                return;
            }

            if (localY >= 32 && localY <= 52 && localX >= 102 && localX <= 166)
            {
                RunSelectedFile();
                return;
            }
            if (localY >= 32 && localY <= 52 && localX >= 174 && localX <= 238)
            {
                if (selectedIndex >= 0)
                {
                    openWindow(new NotepadWindow(fs, files[selectedIndex], X + 40, Y + 40));
                }
                return;
            }

            if (localX >= 6 && localX <= 206 && localY >= 60)
            {
                int idx = (localY - 60) / 22;
                if (idx >= 0 && idx < files.Count)
                {
                    selectedIndex = idx;
                    previewText = fs.ReadFile(files[idx]) ?? "(empty)";
                }
            }
        }
        private void RunSelectedFile()
        {
            if (selectedIndex < 0)
            {
                previewText = "Select the .nm file"; return;
            }
            if (!files[selectedIndex].EndsWith(".nm"))
            {
                previewText = "In this version, \nyou can only read files \nwith the .nm extension."; return;
            }
            if (!config.EnableNumoASM)
            {
                previewText = "NumoASM is disabled!"; return;
            }

            string? code = fs.ReadFile(files[selectedIndex]); 

            if (code == null) { previewText = "File not found"; return; }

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
                previewText = cpu.Output.Length > 0
                    ? "Output:\n" + string.Join("\n", cpu.Output)
                    : "Finished (no output).";
            }
            catch (Exception ex)
            {
                previewText = $"[ASM Error]\n{ex.Message}";
            }

        }
    }
}
