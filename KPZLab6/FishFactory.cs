using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace KPZLab6
{
    public class FishFactory
    {
        private readonly Dictionary<string, FishType> types = new Dictionary<string, FishType>();

        public FishType GetFishType(string name, Image img)
        {
            if (types.TryGetValue(name, out var t)) return t;

            t = new FishType(name, img);
            types[name] = t;
            return t;
        }
    }
}
