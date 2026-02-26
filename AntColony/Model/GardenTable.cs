using AntColony.Presistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntColony.Model
{
    public class GardenTable
    {
        public int Height { get; set; }
        public int Width { get; set; }
        public Node[,] gardenFields {  get; set; }

        public List<Node> FoodNodes { get; set; } = new List<Node>();

        public GardenTable(int height, int width)
        {
            this.Height = height;
            this.Width = width;
            gardenFields = new Node[width, height];

            for(int i = 0; i < width; i++)
            {
                for(int j = 0; j < height; j++)
                {
                    gardenFields[i, j] = new Node(i, j, Node.NodeType.Empty);
                }
            }
        }

        public void AddFood(Node f)
        {
            FoodNodes.Add(f);
        }

        public void LoadFromMapData(MapData mapData)
        {
            Height = mapData.mapHeight;
            Width = mapData.mapWidth;
            gardenFields = new Node[Width, Height];
            FoodNodes.Clear();

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    string element = mapData.map[i][j];
                    Node.NodeType type = element switch
                    {
                        "@" => Node.NodeType.Nest,
                        "#" => Node.NodeType.Obstacle,
                        "*" => Node.NodeType.Food,
                        _ => Node.NodeType.Empty
                    };

                    var node = new Node(i, j, type);
                    if (type == Node.NodeType.Empty && double.TryParse(element, out double pher))
                        node.Pheromone = pher;

                    gardenFields[i, j] = node;
                    if (type == Node.NodeType.Food)
                        FoodNodes.Add(node);
                }
            }

        }
    }

}
