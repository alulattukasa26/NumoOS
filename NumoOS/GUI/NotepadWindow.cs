using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace NumoOS
{
    public class NotepadWindow : Window
    {
        private readonly IFileSystem fs;
        private readonly string fileName;
        private string content;

        private string statusMsg = "Type text, Enter = new line";

        public NotepadWindow(IFileSystem fs, string fileName, int x, int y) : base($"Notepad - {fileName}", x, y, 520, 320)
        {
            this.fs = fs;
            this.fileName = fileName;
            this.content = fs.ReadFile(fileName) ?? "";
        }

        public override void OnKey(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Enter)
            {
                content += "\n";
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (content.Length > 0)
                {
                    content = content.Substring(0, content.Length - 1);
                    statusMsg = "Modified (unsaved)";
                }
            }
            if (!char.IsControl(key.KeyChar))
            {
                content += key.KeyChar;
            }
        }
        public override void OnClick(int localX, int localY)
        {
            if (localX >= 8 && localX <= 84 && localY >= 32 && localY <= 52)
            {
                fs.WriteFile(fileName, content);
                statusMsg = "Saved to disk!";
            }
        }
        protected override void DrawContent(Canvas canvas, Font font)
        {
            canvas.DrawFilledRectangle(Color.LightGray, X + 2, Y + 30, Width - 4, 24);
            canvas.DrawFilledRectangle(Color.ForestGreen, X + 8, Y + 32, 76, 20);
            canvas.DrawString("Save", font, Color.White, X + 22, Y + 34);
            canvas.DrawString(statusMsg, font, Color.Black, X + 96, Y + 34);
            canvas.DrawFilledRectangle(Color.White, X + 6, Y + 56, Width - 12, Height - 62);
            string[] textLines = content.Split('\n');
            int start = Math.Max(0, textLines.Length - 11);
            for (int i = start; i < textLines.Length; i++)
            {
                if (i == textLines.Length - 1)
                {
                    string lineToDraw = textLines[i] + "|";
                    canvas.DrawString(lineToDraw, font, Color.Black, X + 12, Y + 62 + (i - start) * 20);
                }
                else
                {
                    string lineToDraw = textLines[i];
                    canvas.DrawString(lineToDraw, font, Color.Black, X + 12, Y + 62 + (i - start) * 20);
                }
            }
        }
    }
}
