using AntColony.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColonyTets
{
    public class NodeTest
    {
        [Fact]
        public void Constructor_InitializesPropertiesCorrectly()
        {
            var node = new Node(3, 5, Node.NodeType.Food);

            Assert.Equal(3, node.X);
            Assert.Equal(5, node.Y);
            Assert.Equal(Node.NodeType.Food, node.Type);

            Assert.Equal(0.1, node.Pheromone);
            Assert.Equal(-1, node.LastRenderedPheromone);
            Assert.Equal(0, node.FoodCapacity);
            Assert.Equal(0.0, node.Heuristic);
        }

        [Fact]
        public void Equals_ReturnsTrue_ForSameCoordinates()
        {
            var a = new Node(1, 2, Node.NodeType.Empty);
            var b = new Node(1, 2, Node.NodeType.Food);

            Assert.True(a.Equals(b));
        }

        [Fact]
        public void Equals_ReturnsFalse_ForDifferentCoordinates()
        {
            var a = new Node(1, 2, Node.NodeType.Empty);
            var b = new Node(3, 2, Node.NodeType.Empty);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void GetHashCode_IsConsistent_ForSameCoordinates()
        {
            var a = new Node(4, 7, Node.NodeType.Empty);
            var b = new Node(4, 7, Node.NodeType.Food);

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void FoodDepleted_EventIsRaised()
        {
            var node = new Node(0, 0, Node.NodeType.Food)
            {
                FoodCapacity = 1
            };

            bool eventRaised = false;
            (int X, int Y) eventCoords = (-1, -1);

            node.FoodDepleted += (sender, coords) =>
            {
                eventRaised = true;
                eventCoords = coords;
            };

            node.FoodCapacity--;
            node.OnFoodDepleted(node);

            Assert.True(eventRaised);
            Assert.Equal((0, 0), eventCoords);
        }

        [Fact]
        public void CanModifyPheromoneValue()
        {
            var node = new Node(1, 1, Node.NodeType.Empty);

            node.Pheromone = 5.5;

            Assert.Equal(5.5, node.Pheromone);
        }

        [Fact]
        public void CanModifyHeuristicValue()
        {
            var node = new Node(1, 1, Node.NodeType.Empty);

            node.Heuristic = 0.75;

            Assert.Equal(0.75, node.Heuristic);
        }

        [Fact]
        public void CanModifyFoodCapacity()
        {
            var node = new Node(0, 0, Node.NodeType.Food);

            node.FoodCapacity = 12;

            Assert.Equal(12, node.FoodCapacity);
        }
    }
}
