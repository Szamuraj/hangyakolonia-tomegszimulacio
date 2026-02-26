using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public class ConfigData
    {
        public double Alpha { get; set; }
        public double Beta { get; set; }
        public double EvaporationRate { get; set; }
        public double PheromoneDepositFactor { get; set; }
        public int FoodCapacity { get; set; }
    }
}
