using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace KPZLab6
{
    public class Stavok
    {
        public List<Fish> Fishes { get; } = new List<Fish>();
        public FishFactory Factory { get; }

        private readonly Random rnd = new Random();

        // радіус виявлення
        private const int FEAR_RADIUS = 120;
        // стокова швидкість для жертв
        private const int BASE_PREY_SPEED = 3;

        // стокова швидкість для хижаків 
        private const int BASE_PREDATOR_SPEED = 5;

        public Stavok(FishFactory factory)
        {
            Factory = factory;
        }

        public Fish AddFish(string typeName, Image img, Control parent)
        {
            var ft = Factory.GetFishType(typeName, img);

            int fishWidth = 60;
            int fishHeight = 40;

            int maxX = parent.Width - fishWidth;
            int maxY = parent.Height - fishHeight;

            int x = rnd.Next(0, Math.Max(1, maxX));
            int y = rnd.Next(0, Math.Max(1, maxY));

            // швидкість залежить від типу, але для старту:
            int speed = ft.Name.ToLower() == "schuka" ? rnd.Next(5, 10) : rnd.Next(3, 8);
            int dir = rnd.Next(0, 360);

            var fish = new Fish(x, y, speed, dir, ft);
            Fishes.Add(fish);

            parent.Controls.Add(fish.Picture);
            fish.Picture.BringToFront();

            return fish;
        }

        public void MoveAll(Control parent)
        {
            var bounds = new Rectangle(0, 0, parent.Width, parent.Height);

            var predators = Fishes.Where(f => f.IsPredator).ToList();
            var prey = Fishes.Where(f => !f.IsPredator).ToList();

            // ХИЖАк
            foreach (var h in predators)
            {
                Fish closestPrey = null;
                double minDistance = double.MaxValue; // шукає найближчу в будьякому радіусі

                foreach (var p in prey)
                {
                    double distance = Math.Sqrt(Math.Pow(p.X - h.X, 2) + Math.Pow(p.Y - h.Y, 2));

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestPrey = p;
                    }
                }

                if (closestPrey != null && minDistance < FEAR_RADIUS * 2) //реагує в більшому радіусі
                {
                    h.ChangeDirection(closestPrey, BASE_PREDATOR_SPEED, chase: true);
                }
                else
                {
                    h.ResetSpeed(BASE_PREDATOR_SPEED);
                }
            }

            // логіка жертви
            foreach (var p in prey)
            {
                Fish closestPredator = null;
                double minDistance = FEAR_RADIUS;

                foreach (var h in predators)
                {
                    double distance = Math.Sqrt(Math.Pow(p.X - h.X, 2) + Math.Pow(p.Y - h.Y, 2));

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestPredator = h;
                    }
                }

                if (closestPredator != null)
                {
                    p.ChangeDirection(closestPredator, BASE_PREY_SPEED, chase: false);
                }
                else
                {
                    p.ResetSpeed(BASE_PREY_SPEED);
                }
            }

            // Рух усіх рибок
            foreach (var f in Fishes) f.Move(bounds);
        }

        public void Clear(Control parent)
        {
            foreach (var f in Fishes)
            {
                parent.Controls.Remove(f.Picture);
                f.Picture.Dispose();
            }
            Fishes.Clear();
        }
    }
}