using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public class LogData
    {

        public MapData mapData { get; set; } = new MapData();
        public int colonySize { get; set; }
        public List<AntData> Ants { get; set; } = new List<AntData>();
    }
}
