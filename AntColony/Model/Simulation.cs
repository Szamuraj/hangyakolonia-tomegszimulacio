using AntColony.Presistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Model
{
    public class Simulation
    {
        private GardenTable gardenTable;
        private List<Ant> ants = new List<Ant>();
        private double evaporationRate = 0.01;
        private IPresistence _presistence;
        public LogData logData = new LogData();
        public ConfigData configData = new ConfigData();



        public Simulation(IPresistence presistence, ConfigData configData)
        {
            _presistence = presistence;
            this.configData = configData;
        }

        public Simulation(IPresistence presistence, ConfigData configData, GardenTable gardenTable, int AntsNum, int nestX, int nestY)
        {
            _presistence = presistence;
            this.configData = configData;
            this.gardenTable = gardenTable;
            logData.colonySize = AntsNum;
            CalculateAllHeuristics();
            SubscribeToFoodDepletionEvents();
            for (int i = 0; i < AntsNum; i++)
            {
                ants.Add(new Ant(nestX, nestY, configData));

            }
        }

        public void Initialize(GardenTable gardenTable, int antCount, int nestX, int nestY)
        {
            this.gardenTable = gardenTable;
            ants.Clear();
            logData = new LogData();
            logData.colonySize = antCount;

            CalculateAllHeuristics();
            SubscribeToFoodDepletionEvents();

            for(int i = 0;i < antCount;i++)
            {
                ants.Add(new Ant(nestX, nestY, configData));
            }
        }


        private void SubscribeToFoodDepletionEvents()
        {
            foreach (var foodNode in gardenTable.FoodNodes)
            {
                foodNode.FoodDepleted += (sender, coords) =>
                {
                    CalculateAllHeuristics();
                };
            }
        }

        public void CalculateAllHeuristics()
        {
            bool hasFood = gardenTable.FoodNodes != null && gardenTable.FoodNodes.Count > 0;

            for (int x = 0; x < gardenTable.Width; x++)
            {
                for (int y = 0; y < gardenTable.Height; y++)
                {
                    var node = gardenTable.gardenFields[x, y];
                    if (!hasFood)
                    {
                        node.Heuristic = 0.0;
                    }
                    else
                    {
                        node.Heuristic = 1.0 / (CalculateDistanceToClosestFood(node) + 1.0);
                    }
                }
            }

        }

        private double CalculateDistanceToClosestFood(Node node)
        {
            double minDistance = double.MaxValue;
            foreach (var foodNode in gardenTable.FoodNodes)
            {
                double distance = Math.Abs(node.X - foodNode.X) + Math.Abs(node.Y - foodNode.Y);
                if (distance < minDistance)
                {
                    minDistance = distance;
                }
            }
            return minDistance;
        }

        public void Step()
        {
            foreach (Ant ant in ants)
            {
                ant.Move(gardenTable);
                
            }

            EvaporatePheromones();
        }

        public void StepBack()
        {
            foreach (Ant ant in ants)
            {
                ant.MoveBack(gardenTable);

            }
        }

        private void EvaporatePheromones()
        {
            for(int i = 0; i < gardenTable.Width; i++)
            {
                for(int j = 0; j < gardenTable.Height; j++)
                {
                    gardenTable.gardenFields[i, j].Pheromone *= configData.EvaporationRate;
                }
            }
        }

        public List<Ant> GetAnts()
        {
            return ants;
        }

        public async Task SaveLogFile(string path)
        {
            LogDataSetup();
            await _presistence.SaveLogFile(logData, path);
            
        }

        public void LoadAntsFromLog(List<AntData> antsLog)
        {
            ants = antsLog.Select(antLog => new Ant(antLog.X, antLog.Y, configData)
            {
                carryingFood = antLog.CarryingFood,
                fullPathHead = antLog.FullPathHead,
                fullPath = antLog.FullPathX.Select((x, idx) => new Node(x, antLog.FullPathY[idx], Node.NodeType.Empty)).ToList()
            }).ToList();
        }

        public async Task LoadLogFile(string path)
        {
            logData = await _presistence.LoadLogFile(path);

            gardenTable = new GardenTable(logData.mapData.mapHeight, logData.mapData.mapWidth);
            gardenTable.LoadFromMapData(logData.mapData);
            SubscribeToFoodDepletionEvents();

            ants = logData.Ants.Select(antLog => new Ant(antLog.X, antLog.Y, configData)
            {
                carryingFood = antLog.CarryingFood,
                fullPathHead = antLog.FullPathHead,
                fullPath = antLog.FullPathX.Select((x, idx) => new Node(x, antLog.FullPathY[idx], Node.NodeType.Empty)).ToList()
            }).ToList();
        }

        private void LogDataSetup()
        {
            logData.mapData.map = new List<List<string>>();
            logData.mapData.mapWidth = gardenTable.Width;
            logData.mapData.mapHeight = gardenTable.Height;

            for (int i = 0; i < gardenTable.Width; i++)
            {
                var row = new List<string>();
                for (int j = 0; j < gardenTable.Height; j++)
                {
                    string element = gardenTable.gardenFields[i, j].Type switch
                    {
                        Node.NodeType.Empty => gardenTable.gardenFields[i,j].Pheromone.ToString(),
                        Node.NodeType.Nest => "@",
                        Node.NodeType.Obstacle => "#",
                        Node.NodeType.Food => "*",
                        _ => "?"
                    };
                    row.Add(element);
                }
                logData.mapData.map.Add(row);
            }

            logData.Ants.Clear();
            foreach (var ant in ants)
            {
                logData.Ants.Add(new AntData
                {
                    X = ant.X,
                    Y = ant.Y,
                    CarryingFood = ant.carryingFood,
                    FullPathHead = ant.fullPathHead,
                    FullPathX = ant.fullPath.Select(n => n.X).ToList(),
                    FullPathY = ant.fullPath.Select(n => n.Y).ToList()
                });
            }
        }
    }
}
