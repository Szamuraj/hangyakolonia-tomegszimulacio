using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public class MapData
    {
        public int mapHeight { get; set; }
        public int mapWidth { get; set; }
        public List<List<string>> map { get; set; } = new List<List<string>>();
    }
}
