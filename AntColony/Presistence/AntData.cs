using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public class AntData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool CarryingFood { get; set; }
        public List<int> FullPathX { get; set; } = new List<int>();
        public List<int> FullPathY { get; set; } = new List<int>();
        public int FullPathHead { get; set; }
    }
}


