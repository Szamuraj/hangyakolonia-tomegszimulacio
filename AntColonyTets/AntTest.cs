using AntColony.Model;
using AntColony.Presistence;

namespace AntColonyTets
{
    public class AntTest
    {
        private ConfigData DefaultConfig()
        {
            return new ConfigData
            {
                Alpha = 1,
                Beta = 1,
                PheromoneDepositFactor = 1.0,
                EvaporationRate = 0.9,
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

        [Fact]
        public void Constructor_ShouldInitializeAntCorrectly()
        {
            var config = DefaultConfig();
            var ant = new Ant(1, 2, config);

            Assert.Equal(1, ant.X);
            Assert.Equal(2, ant.Y);
            Assert.False(ant.carryingFood);
            Assert.False(ant.deadEnd);
            Assert.Equal(0, ant.fullPathHead);
        }

        [Fact]
        public void MoveBack_ShouldMoveAlongFullPathBackwards()
        {
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var ant = new Ant(1, 1, config);

            ant.fullPath.Add(table.gardenFields[1, 1]);
            ant.fullPath.Add(table.gardenFields[1, 2]);
            ant.fullPath.Add(table.gardenFields[1, 3 - 1]);

            ant.fullPathHead = 2;

            ant.MoveBack(table);

            Assert.Equal(1, ant.fullPathHead);
            Assert.Equal(1, ant.X);
            Assert.Equal(2, ant.Y);
        }

        [Fact]
        public void Ant_ShouldPickUpFoodAndSetCarryingFood()
        {
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var food = new Node(1, 2, Node.NodeType.Food);
            food.FoodCapacity = 3;
            table.gardenFields[1, 2] = food;

            var ant = new Ant(1, 1, config);

            ant.Move(table); 

            Assert.True(ant.carryingFood);
            Assert.Equal(1, ant.X);
            Assert.Equal(2, ant.Y);
            Assert.Equal(2, food.FoodCapacity);
        }

        [Fact]
        public void Ant_ShouldEnterDeadEndWhenNoUnvisitedNeighbours()
        {
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            table.gardenFields[0, 1].Type = Node.NodeType.Obstacle;
            table.gardenFields[2, 1].Type = Node.NodeType.Obstacle;
            table.gardenFields[1, 0].Type = Node.NodeType.Obstacle;
            table.gardenFields[1, 2].Type = Node.NodeType.Obstacle;

            var ant = new Ant(1, 1, config);

            ant.Move(table);

            Assert.True(ant.deadEnd);
        }

        [Fact]
        public void Ant_WhenCarryingFood_ShouldDepositPheromoneOnWayBack()
        {
            var config = DefaultConfig();
            var table = CreateSimpleTable();

            var start = table.gardenFields[1, 1];

            var food = new Node(1, 2, Node.NodeType.Food);
            food.FoodCapacity = 1;
            table.gardenFields[1, 2] = food;

            var ant = new Ant(1, 1, config);

            ant.Move(table);

            Assert.True(ant.carryingFood);
            Assert.Equal(1, ant.X);
            Assert.Equal(2, ant.Y);

            double before = table.gardenFields[1, 1].Pheromone;

            ant.Move(table);

            double after = table.gardenFields[1, 1].Pheromone;

            Assert.True(after > before);
        }
    }
}