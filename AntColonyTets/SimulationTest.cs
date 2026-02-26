using AntColony.Model;
using AntColony.Presistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColonyTets
{
    public class SimulationTest
    {
        private ConfigData DefaultConfig()
        {
            return new ConfigData
            {
                Alpha = 1,
                Beta = 1,
                EvaporationRate = 0.9,
                PheromoneDepositFactor = 1.0,
                FoodCapacity = 5
            };
        }

        private GardenTable CreateSimpleTable()
        {
            var t = new GardenTable(3, 3);
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    t.gardenFields[x, y] = new Node(x, y, Node.NodeType.Empty);
            return t;
        }
        private class FakePersistence : IPresistence
        {
            public LogData SavedLog;
            public ConfigData SavedConfig;

            public Task SaveLogFile(LogData log, string path)
            {
                SavedLog = log;
                return Task.CompletedTask;
            }

            public Task<LogData> LoadLogFile(string path)
            {
                return Task.FromResult(SavedLog);
            }

            public Task<ConfigData> LoadConfigFile(string path)
            {
                return Task.FromResult(SavedConfig ?? new ConfigData());
            }
        }


        [Fact]
        public void Initialize_ShouldCreateCorrectNumberOfAnts()
        {
            var p = new FakePersistence();
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var sim = new Simulation(p, config);
            sim.Initialize(table, antCount: 10, nestX: 1, nestY: 1);

            var ants = sim.GetAnts();

            Assert.Equal(10, ants.Count);
            Assert.All(ants, a =>
            {
                Assert.Equal(1, a.X);
                Assert.Equal(1, a.Y);
            });
        }

        [Fact]
        public void Step_ShouldEvaporatePheromones()
        {
            var p = new FakePersistence();
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            table.gardenFields[1, 1].Pheromone = 1.0;

            var sim = new Simulation(p, config, table, AntsNum: 0, nestX: 1, nestY: 1);

            sim.Step(); 

            Assert.True(table.gardenFields[1, 1].Pheromone < 1.0);
        }

        [Fact]
        public void StepBack_ShouldMoveAntsBackward()
        {
            var p = new FakePersistence();
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var sim = new Simulation(p, config, table, AntsNum: 1, nestX: 1, nestY: 1);
            var ant = sim.GetAnts()[0];

            ant.fullPath.Add(table.gardenFields[1, 1]);
            ant.fullPath.Add(table.gardenFields[1, 2]);
            ant.fullPathHead = 1;

            sim.StepBack();

            Assert.Equal(1, ant.X);
            Assert.Equal(1, ant.Y);
            Assert.Equal(0, ant.fullPathHead);
        }

        [Fact]
        public async Task SaveLogFile_ShouldStoreLogDataInPersistence()
        {
            var p = new FakePersistence();
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var sim = new Simulation(p, config, table, AntsNum: 2, nestX: 1, nestY: 1);

            await sim.SaveLogFile("filePath");

            Assert.NotNull(p.SavedLog);
            Assert.Equal(2, p.SavedLog.colonySize);
            Assert.Equal(3, p.SavedLog.mapData.mapWidth);
            Assert.Equal(3, p.SavedLog.mapData.mapHeight);
        }

        [Fact]
        public async Task LoadLogFile_ShouldRecreateMapAndAntsCorrectly()
        {
            var p = new FakePersistence();
            var config = DefaultConfig();

            // Prepare stored log
            var original = new LogData
            {
                mapData = new MapData
                {
                    mapWidth = 2,
                    mapHeight = 2,
                    map = new List<List<string>>
                {
                    new() { ".", "*" },
                    new() { "@", "." }
                }
                },
                colonySize = 1,
                Ants = new List<AntData>
            {
                new AntData
                {
                    X = 1,
                    Y = 0,
                    CarryingFood = false,
                    FullPathHead = 0,
                    FullPathX = new List<int> { 1 },
                    FullPathY = new List<int> { 0 }
                }
            }
            };

            p.SavedLog = original;

            var sim = new Simulation(p, config);
            await sim.LoadLogFile("dummy");

            var ants = sim.GetAnts();
            Assert.Single(ants);

            Assert.Equal(1, ants[0].X);
            Assert.Equal(0, ants[0].Y);

            Assert.Equal(Node.NodeType.Food, sim.logData.mapData.map[0][1] == "*"
                ? Node.NodeType.Food
                : Node.NodeType.Empty);
        }
    }
}
