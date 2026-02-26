using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AntColony.Presistence
{
    public class Presistance : IPresistence
    {
        public async Task SaveLogFile(LogData logData, string path)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize<LogData>(logData, options);
                await File.WriteAllTextAsync(path, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Cannot save log file" + ex);
            }
        }

        public async Task<LogData> LoadLogFile(string path)
        {
            LogData? data;

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"File not found: {path}");
            }
            else
            {
                using FileStream openStream = File.OpenRead(path);
                data = await JsonSerializer.DeserializeAsync<LogData>(openStream);
                if (data == null)
                {
                    throw new JsonException($"Cannot load file from {path}");
                }
            }

            return data;
        }

        public async Task<ConfigData> LoadConfigFile(string path)
        {
            ConfigData? data;

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"File not found: {path}");
            }
            else
            {
                using FileStream openStream = File.OpenRead(path);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                };
                data = await JsonSerializer.DeserializeAsync<ConfigData>(openStream, options);
                if(data == null)
                {
                    throw new JsonException($"Cannot load file from {path}");
                }
            }

            return data;
        }

    }
}
