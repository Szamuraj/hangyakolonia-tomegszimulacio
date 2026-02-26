using AntColony.Presistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Model
{
    public class Ant
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool carryingFood { get; set; } = false;
        public bool deadEnd { get; set; } = false;

        private double pheromoneDelta = 0;
        private Stack<Node> path = new Stack<Node>();
        public List<Node> fullPath = new List<Node>();
        public int fullPathHead { get; set; }
        private static Random rand = new Random();

        private Queue<Node> visited = new Queue<Node>();
        private const int maxVisitedSize = 50;

        private ConfigData configData;



        public Ant(int x, int y, ConfigData configData)
        {
            this.X = x;
            this.Y = y;
            this.configData = configData;
            fullPathHead = 0;
        }


        public void MoveBack(GardenTable table)
        {
            if (fullPathHead > 0)
            {
                fullPathHead--;
                var node = fullPath[fullPathHead];
                X = node.X; 
                Y = node.Y;
            }
        }

        public void Move(GardenTable table)
        {
            if(fullPathHead < fullPath.Count - 1)
            {
                fullPathHead++;
                X = fullPath[fullPathHead].X;
                Y = fullPath[fullPathHead].Y;
                return;

            }
            if (carryingFood)
            {
                if (path.Count > 0)
                {
                    Node previousNode = path.Pop();
                    X = previousNode.X;
                    Y = previousNode.Y;

                    table.gardenFields[X, Y].Pheromone += pheromoneDelta;
                }
                else
                {
                    carryingFood = false;
                    path.Clear();
                    
                }

                fullPath.Add(table.gardenFields[X, Y]);
                fullPathHead = fullPath.Count - 1;

                return;
            }
            else if (deadEnd)
            {
                if (path.Count > 0)
                {
                    Node previousNode = path.Pop();
                    fullPath.Add(previousNode);
                    fullPathHead++;
                    X = previousNode.X;
                    Y = previousNode.Y;

                }
                else
                {
                    deadEnd = false;
                    visited.Clear();
                }

                fullPath.Add(table.gardenFields[X, Y]);
                fullPathHead = fullPath.Count - 1;
                return;
            }

            List<Node> neighbours = GetValidNeighbours(table);
            var unvisitedNeighbours = neighbours.Where(n => !visited.Contains(n)).ToList();


            if (unvisitedNeighbours.Count == 0) 
                return;

            Node foodNode = neighbours.FirstOrDefault(n => n.Type == Node.NodeType.Food);
            if (foodNode != null)
            {
                carryingFood = true;
                path.Push(table.gardenFields[X, Y]); 
                X = foodNode.X;
                Y = foodNode.Y;
                               
                visited.Clear();

                if(configData.FoodCapacity > 0)
                    foodNode.FoodCapacity--;


                if(foodNode.FoodCapacity <= 0)
                {
                    foodNode.Type = Node.NodeType.Empty;
                    foodNode.FoodCapacity = 0;
                    foodNode.OnFoodDepleted(foodNode);
                }
                double totalPathLength = path.Count + 1;
                pheromoneDelta = configData.PheromoneDepositFactor / totalPathLength;



                deadEnd = true;
                fullPath.Add(table.gardenFields[X, Y]);
                fullPathHead = fullPath.Count - 1;
                return;
            }



            Node next = ChooseByPheromone(unvisitedNeighbours);
            path.Push(table.gardenFields[X, Y]);
            fullPath.Add(table.gardenFields[X, Y]);
            fullPathHead = fullPath.Count - 1;
            X = next.X;
            Y = next.Y;

            Node currentNode = table.gardenFields[X, Y];
            visited.Enqueue(currentNode);
            if(visited.Count > maxVisitedSize)
            {
                visited.Dequeue();
            }

           
        }


        private Node ChooseByPheromone(List<Node> nodes)
        {
            double alpha = configData.Alpha;
            double beta = configData.Beta; 

            var scores = nodes.Select(n =>
            {
                double pheromone = Math.Pow(n.Pheromone + 0.01, alpha);
                double heuristic = Math.Pow(n.Heuristic + 0.01, beta);
                double score = pheromone * heuristic;
                return new { Node = n, Score = score };
            }).ToList();

            double total = scores.Sum(s => s.Score);
            double r = rand.NextDouble() * total;

            double cumulative = 0;
            foreach (var s in scores)
            {
                cumulative += s.Score;
                if (r <= cumulative)
                    return s.Node;
            }

            return scores.Last().Node;
        }

      

        private List<Node> GetValidNeighbours(GardenTable table)
        {
            List<Node> neighbours = new List<Node>();

            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int newX = X + dx[i];
                int newY = Y + dy[i];

                if (newX >= 0 && newX < table.Width && newY >= 0 && newY < table.Height)
                {
                    Node node = table.gardenFields[newX, newY];

                    if (node.Type != Node.NodeType.Obstacle)
                    {
                        neighbours.Add(node);
                    }
                }
            }

            return neighbours;
        }



    }
}
