using AntColony.Model;
using AntColony.Presistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColonyTets
{
    public class GardenAndNodeTests
    {

        [Fact]
        public void Constructor_ShouldInitializeGridCorrectly()
        {
            var table = new GardenTable(height: 50, width: 90);

            Assert.Equal(50, table.Height);
            Assert.Equal(90, table.Width);

            Assert.NotNull(table.gardenFields);

            for (int x = 0; x < table.Width; x++)
            {
                for (int y = 0; y < table.Height; y++)
                {
                    Assert.NotNull(table.gardenFields[x, y]);
                    Assert.Equal(Node.NodeType.Empty, table.gardenFields[x, y].Type);
                }
            }
        }

        [Fact]
        public void AddFood_ShouldStoreFoodNodeInList()
        {
            var table = new GardenTable(10, 10);

            var node = new Node(2, 3, Node.NodeType.Food)
            {
                FoodCapacity = 5
            };

            table.AddFood(node);

            Assert.Single(table.FoodNodes);
            Assert.Contains(node, table.FoodNodes);
        }


        [Fact]
        public void LoadFromMapData_ShouldLoadStructureCorrectly()
        {
            var map = new MapData
            {
                mapWidth = 3,
                mapHeight = 3,
                map = new List<List<string>>
            {
                new() { "@", ".", "*" },
                new() { "#", ".", "." },
                new() { ".", ".", "#" }
            }
            };

            var table = new GardenTable(1, 1);
            table.LoadFromMapData(map);

            Assert.Equal(3, table.Width);
            Assert.Equal(3, table.Height);

            Assert.Equal(Node.NodeType.Nest, table.gardenFields[0, 0].Type);
            Assert.Equal(Node.NodeType.Food, table.gardenFields[0, 2].Type);
            Assert.Equal(Node.NodeType.Obstacle, table.gardenFields[1, 0].Type);

            Assert.Single(table.FoodNodes);
        }

    }
}