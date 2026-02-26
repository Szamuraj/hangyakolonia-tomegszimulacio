using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Model
{
    public class Node
    {
        public int X { get; set; }
        public int Y { get; set; }
        public double Pheromone { get; set; } = 0.1;
        public double LastRenderedPheromone = -1;
        public int FoodCapacity { get; set; } = 0;
        public NodeType Type { get; set; }

        public double Heuristic { get; set; } = 0.0;

        public event EventHandler<(int X, int Y)>? FoodDepleted;

        public virtual void OnFoodDepleted(Node currentNode)
        {
            FoodDepleted?.Invoke(this, (currentNode.X, currentNode.Y));
        }


        public enum NodeType
        {
            Obstacle,
            Nest,
            Food,
            Empty
        }


        public Node(int x, int y, NodeType t)
        {
            this.X = x;
            this.Y = y;
            this.Type = t;
        }

        public override bool Equals(object obj)
        {
            return obj is Node other && this.X == other.X && this.Y == other.Y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}
