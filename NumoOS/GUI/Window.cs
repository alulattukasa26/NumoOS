using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;

namespace NumoOS
{
    public abstract class Window
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string Title { get; set; }
        public bool IsOpen { get; set; } = true;

        protected Window(string title, int x, int y, int width, int height)
        {
            Title = title;
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public void Draw(Canvas canvas, Font font, bool isActive)
        {
            canvas.DrawFilledRectangle(Color.FromArgb(10, 14, 22), X + 5, Y + 5, Width, Height);

            canvas.DrawFilledRectangle(Color.FromArgb(30, 34, 42), X, Y, Width, Height);

            Color borderColor = isActive ? Color.FromArgb(0, 180, 216) : Color.FromArgb(75, 85, 99);
            canvas.DrawRectangle(borderColor, X, Y, Width, Height);

            Color headerColor = isActive ? Color.FromArgb(15, 76, 117) : Color.FromArgb(45, 50, 60);
            canvas.DrawFilledRectangle(headerColor, X + 2, Y + 2, Width - 4, 28);
            canvas.DrawString(Title, font, Color.White, X + 10, Y + 8);

            canvas.DrawFilledRectangle(Color.FromArgb(200, 50, 60), X + Width - 26, Y + 5, 21, 21);
            canvas.DrawString("X", font, Color.White, X + Width - 19, Y + 7);

            DrawContent(canvas, font);
        }


        protected abstract void DrawContent(Canvas canvas, Font font);

        public virtual void OnKey(ConsoleKeyInfo key) { }

        public virtual void OnClick(int localX, int localY) { }
    }
}
