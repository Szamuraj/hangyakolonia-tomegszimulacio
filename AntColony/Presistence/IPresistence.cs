using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public interface IPresistence
    {
        public Task<LogData> LoadLogFile(string path);

        public Task SaveLogFile(LogData logData, string path);

        public Task<ConfigData> LoadConfigFile(string path);


    }
}
