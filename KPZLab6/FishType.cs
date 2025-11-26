using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace KPZLab6
{
    public class FishType
    {
        public string Name { get; }
        public Image Image { get; }
        public int Width => Image?.Width ?? 32;
        public int Height => Image?.Height ?? 32;

        public FishType(string name, Image image)
        {
            Name = name;
            Image = image;
        }
    }
}
