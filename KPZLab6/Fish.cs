using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace KPZLab6
{
    public class Fish
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Speed { get; set; }
        public double Direction { get; set; }
        public FishType Type { get; }
        public PictureBox Picture { get; }

        public bool IsPredator { get; }

        public Fish(int x, int y, int speed, int direction, FishType type)
        {
            X = x; Y = y; Speed = speed; Direction = direction; Type = type;

            IsPredator = (type.Name.ToLower() == "schuka");

            const int FISH_WIDTH = 60;
            const int FISH_HEIGHT = 40;

            Picture = new PictureBox
            {
                Image = Type.Image,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = FISH_WIDTH,
                Height = FISH_HEIGHT,
                Left = X,
                Top = Y,
                BackColor = Color.Transparent
            };
        }

        public void Move(Rectangle bounds)
        {
            double rad = Direction * Math.PI / 180.0;

            X += (int)(Math.Cos(rad) * Speed);
            Y += (int)(Math.Sin(rad) * Speed);

            //відскок від країв
            if (X < bounds.Left)
            {
                X = bounds.Left;
                Direction = 180 - Direction;
            }
            else if (X + Picture.Width > bounds.Right)
            {
                X = bounds.Right - Picture.Width;
                Direction = 180 - Direction;
            }

            if (Y < bounds.Top)
            {
                Y = bounds.Top;
                Direction = 360 - Direction;
            }
            else if (Y + Picture.Height > bounds.Bottom)
            {
                Y = bounds.Bottom - Picture.Height;
                Direction = 360 - Direction;
            }

            Direction = ((Direction % 360) + 360) % 360;

            Picture.Left = X;
            Picture.Top = Y;
        }
        // міняє напрямок руху (втеча від/переслідування іншої риби)
        public void ChangeDirection(Fish target, int baseSpeed, bool chase)
        {
            // Вектор від поточної риби до цілі
            double dx = target.X - X;
            double dy = target.Y - Y;

            // Розрахунок кута до цілі
            Direction = Math.Atan2(dy, dx) * 180 / Math.PI;

            if (chase)
            {
                // Х: прискорюється для переслідування
                Speed = Math.Min(baseSpeed + 2, Speed + 1);
            }
            else
            {
                // Ж: розвертається і прискорюється для втечі
                Direction += 180;
                Speed = Math.Min(baseSpeed + 4, Speed + 2);
            }

            Direction = ((Direction % 360) + 360) % 360;
        }
        // Скидає швидкість риби до базової.

        public void ResetSpeed(int baseSpeed)
        {
            if (Speed > baseSpeed)
            {
                Speed = baseSpeed;
            }
        }
    }
}
