using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AntColony.Model;
using AntColony.Presistence;
using System.Windows.Threading;
using System.Diagnostics;
using System.Text.Json.Serialization;
using Microsoft.Win32;

namespace AntColonyWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private bool isAntNestPlaced = false;
        private ButtonType activeButton = ButtonType.None;
        private UIElement previewObject = null;
        private ButtonType previewType = ButtonType.None;
        private ConfigData configData = new ConfigData
        {
            Alpha = 5.0,
            Beta = 3.0,
            EvaporationRate = 0.995,
            PheromoneDepositFactor = 10,
            FoodCapacity = 1000
        };
        private GardenTable garden;
        private Simulation simulation;
        private Point nestCoord = new Point(-1,-1);
        private const int cellSize = 10;
        private DispatcherTimer simulationTimer;
        private List<Ellipse> antEllipses = new List<Ellipse>();
        private Rectangle[,] pheromoneRectangles;
        private const int antSize = 6;
        private bool isSimulationRunning = false;
        private bool isPaused = false;
        private bool showPheromones = true;
        private IPresistence presistence = new Presistance();
        private LogData simulationLogData = new LogData();
        private Dictionary<(int X, int Y), Rectangle> foodVisuals = new();
        private Dictionary<ButtonType, Func<UIElement>> objectStorage = new()
        {
            { ButtonType.SquareObstacle, () => new Rectangle { Fill = new SolidColorBrush(Colors.Blue), Width = 10, Height = 10, Opacity = 0.5 } },
            { ButtonType.RectangleObstacle, () => new Rectangle { Fill = new SolidColorBrush(Colors.Blue), Width = 100, Height = 20, Opacity = 0.5} },
            { ButtonType.CircleObstacle, () => {
                int diameterCells = 6; 
                var canvas = new Canvas
                {
                    Width = diameterCells * cellSize,
                    Height = diameterCells * cellSize,
                   Opacity = 0.5
                };
                    
                double radius = (diameterCells - 1) / 2.0;
                for (int cx = 0; cx < diameterCells; cx++)
                {
                    for (int cy = 0; cy < diameterCells; cy++)
                    {
                        double dx = cx - radius;
                        double dy = cy - radius;
                        if (dx * dx + dy * dy <= radius * radius + 0.25) 
                        {
                            var pixel = new Rectangle
                            {
                                Width = cellSize,
                                Height = cellSize,
                                Fill = new SolidColorBrush(Colors.Blue),
                                Opacity = 0.8
                            };
                            Canvas.SetLeft(pixel, cx * cellSize);
                            Canvas.SetTop(pixel, cy * cellSize);
                            canvas.Children.Add(pixel);
                        }
                    }
                }

                return canvas as UIElement;
            } },
            { ButtonType.VerticalObstacle, () => new Rectangle { Fill = new SolidColorBrush(Colors.Blue), Width = 30, Height = 200, Opacity = 0.5 } },
            { ButtonType.Food, () => new Rectangle { Fill = new SolidColorBrush(Colors.Yellow), Width = 10, Height = 10, Opacity = 0.5 } },
            { ButtonType.AntNest, () => new Rectangle { Fill = new SolidColorBrush(Colors.Brown), Width = 10, Height = 10, Opacity = 0.5} }
        };

        public enum ButtonType
        {
            None,
            SquareObstacle,
            RectangleObstacle,
            CircleObstacle,
            VerticalObstacle,
            Food,
            AntNest
        }


        public event EventHandler<(int X, int Y)> ? FoodDepleted;
        public MainWindow()
        {
            InitializeComponent();
            int cols = (int)(GameCanvas.Width / cellSize);
            int rows = (int)(GameCanvas.Height / cellSize);
            garden = new GardenTable(rows, cols);
            DrawGrid();
            simulation = new Simulation(presistence, configData);
        }

        private void MainWindow_StartUp(object? sender, EventArgs e)
        {

        }

        private void DrawGrid()
        {
            for(int i = 0; i < GameCanvas.Width; i += cellSize)
            {
                Line l = new Line
                {
                    X1 = i,
                    X2 = i,
                    Y1 = 0,
                    Y2 = GameCanvas.Height - 1,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 0.5

                };
                GameCanvas.Children.Add(l);
            
            }

            for (int j = 0; j < GameCanvas.Height; j += cellSize)
            {
                Line l = new Line
                {
                    Y1 = j,
                    Y2 = j,
                    X1 = 0,
                    X2 = GameCanvas.Width - 1,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 0.5

                };
                GameCanvas.Children.Add(l);
            }


        }



        private void SelectSquareObstacleButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeButton == ButtonType.SquareObstacle)
            {
                activeButton = ButtonType.None;
                ObsSquareButton.Background = Brushes.LightGray;
            }
            else
            {
                activeButton = ButtonType.SquareObstacle;
                RemoveButtonHighlights();
                ObsSquareButton.Background = Brushes.LightBlue;
            }
        }

        private void SelectRectangleObstacleButton_Click(object sender, RoutedEventArgs e)
        {
            if(activeButton == ButtonType.RectangleObstacle)
            {
                activeButton = ButtonType.None;
                ObsRectangleButton.Background = Brushes.LightGray;

            }
            else
            {
                activeButton = ButtonType.RectangleObstacle;
                RemoveButtonHighlights();
                ObsRectangleButton.Background = Brushes.LightBlue;
            }
        }

        private void SelectCircleObstacleButton_Click(object sender, RoutedEventArgs e)
        {
            if(activeButton == ButtonType.CircleObstacle)
            {
                activeButton = ButtonType.None;
                ObsCircleButton.Background = Brushes.LightGray;
            }
            else
            {
                activeButton = ButtonType.CircleObstacle;
                RemoveButtonHighlights();
                ObsCircleButton.Background = Brushes.LightBlue;
            }
        }

        private void SelectVerticalLineObstacleButton_Click(object sender, RoutedEventArgs e)
        {
            if(activeButton == ButtonType.VerticalObstacle)
            {
                activeButton = ButtonType.None;
                ObsVerticalLineButton.Background = Brushes.LightGray;
            }
            else
            {
                activeButton = ButtonType.VerticalObstacle;
                RemoveButtonHighlights();
                ObsVerticalLineButton.Background = Brushes.LightBlue;
            }
        }

        private void SelectFoodButton_Click(object sender, RoutedEventArgs e)
        {
            if(activeButton == ButtonType.Food)
            {
                activeButton = ButtonType.None;
                FoodButton.Background = Brushes.LightGray;
            }
            else
            {
                activeButton = ButtonType.Food;
                RemoveButtonHighlights();
                FoodButton.Background = Brushes.LightBlue;

            }
        }

        private void SelectAntNestButton_Click(Object sender, RoutedEventArgs e)
        {
            if (activeButton == ButtonType.AntNest)
            {
                activeButton = ButtonType.None;
                AntNestButton.Background = Brushes.LightGray;
            }
            else
            {
                activeButton = ButtonType.AntNest;
                RemoveButtonHighlights();
                AntNestButton.Background = Brushes.LightBlue;
            }

        }

        private void DeleteButton_Click( object sender, RoutedEventArgs e )
        {
            simulationTimer?.Stop();
            simulationTimer = null;

            GameCanvas.Children.Clear();
            DrawGrid();

            int cols = (int)(GameCanvas.Width / cellSize);
            int rows = (int)(GameCanvas.Height / cellSize);
            garden = new GardenTable(rows, cols);

            antEllipses.Clear();
            foodVisuals.Clear();

            isAntNestPlaced = false;
            isSimulationRunning = false;
            isPaused = false;
            nestCoord = new Point(-1, -1);
            simulationLogData = new LogData();

            PauseResumeButton.IsEnabled = false;
            PauseResumeButton.Content = "Pause";

            AntCountSlider.IsEnabled = true;
            ObsSquareButton.IsEnabled = true;
            ObsCircleButton.IsEnabled = true;
            ObsRectangleButton.IsEnabled = true;
            ObsVerticalLineButton.IsEnabled = true;
            AntNestButton.IsEnabled = true;
            FoodButton.IsEnabled = true;
            ConfigButton.IsEnabled = true;
            LoadButton.IsEnabled = true;

            ForwardButton.IsEnabled = false;
            BackwardButton.IsEnabled = false;
            SlowerButton.IsEnabled = false;
            FasterButton.IsEnabled = false;
            SaveButton.IsEnabled = false;

        }

        private void PauseResumeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isSimulationRunning)
                return;

            isPaused = !isPaused;
            PauseResumeButton.Content = isPaused ? "Resume" : "Pause";

            ForwardButton.IsEnabled = isPaused;
            BackwardButton.IsEnabled = isPaused;


            FasterButton.IsEnabled = !isPaused;
            SlowerButton.IsEnabled = !isPaused;

            SaveButton.IsEnabled = isPaused;

            DeleteButton.IsEnabled = isPaused;
        }

        private void SpeedUpButton_Click(object sender, RoutedEventArgs e)
        {
            if(simulationTimer != null && simulationTimer.Interval.TotalMilliseconds > 5)
            {
                simulationTimer.Interval = TimeSpan.FromMilliseconds(simulationTimer.Interval.TotalMilliseconds / 2);
            }
        }

        private void SlowDownButton_Click(object sender, RoutedEventArgs e)
        {
            if (simulationTimer != null && simulationTimer.Interval.TotalMilliseconds < 5000)
            {
                simulationTimer.Interval = TimeSpan.FromMilliseconds(simulationTimer.Interval.TotalMilliseconds * 2);
            }
        }

        private void TogglePheromones_Click(object sender, RoutedEventArgs e)
        {
            showPheromones = !showPheromones;

            if(!showPheromones)
            {
                TogglePheromonesButton.Content = "TogglePheromones: OFF";
                for (int i = 0; i < garden.Width; i++)
                {
                    for(int j = 0; j < garden.Height; j++)
                    {
                        pheromoneRectangles[i,j].Opacity = 0;
                    }
                }
            }
            else
            {
                TogglePheromonesButton.Content = "TogglePheromones: ON";
                for (int i = 0; i < garden.Width; i++)
                {
                    for(int j = 0; j < garden.Height; j++)
                    {
                        Node node = garden.gardenFields[i, j];
                        double opacity = Math.Min(node.Pheromone / 10.0, 1.0);
                        pheromoneRectangles[i, j].Opacity = opacity;
                    }
                }
            }
        }

        private void StepForward_Click(object sender, RoutedEventArgs e)
        {
            if(isPaused)
            {
                simulation.Step();

                var ants = simulation.GetAnts();
                if (showPheromones)
                {
                    UpdatePheromoneVisualization();

                }

                for (int i = 0; i < ants.Count; i++)
                {
                    var ant = ants[i];
                    var ellipse = antEllipses[i];

                    if (ants[i].carryingFood)
                    {
                        ellipse.Fill = Brushes.Brown;
                    }
                    else
                    {
                        ellipse.Fill = Brushes.Black;
                    }

                    Canvas.SetLeft(ellipse, ant.X * cellSize + (cellSize - antSize) / 2);
                    Canvas.SetTop(ellipse, ant.Y * cellSize + (cellSize - antSize) / 2);
                    Canvas.SetZIndex(ellipse, 2);

                }
            }

            return;
        }

        private void StepBackward_Click(object sender, RoutedEventArgs e)
        {
            if (isPaused)
            {
                simulation.StepBack();

                var ants = simulation.GetAnts();
                if (showPheromones)
                {
                    UpdatePheromoneVisualization();

                }

                for (int i = 0; i < ants.Count; i++)
                {
                    var ant = ants[i];
                    var ellipse = antEllipses[i];

                    if (ants[i].carryingFood)
                    {
                        ellipse.Fill = Brushes.Brown;
                    }
                    else
                    {
                        ellipse.Fill = Brushes.Black;
                    }

                    Canvas.SetLeft(ellipse, ant.X * cellSize + (cellSize - antSize) / 2);
                    Canvas.SetTop(ellipse, ant.Y * cellSize + (cellSize - antSize) / 2);
                }
            }

            return;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Simulation Log (*.json)|*.json",
                FileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + "_log.json"
            };

            if(dialog.ShowDialog() == true)
            {
                try
                {
                    await simulation.SaveLogFile(dialog.FileName);
                    MessageBox.Show("Log file saved successfully.");
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error while saving the log file: " + ex.Message);
                }
            }

                
        }

        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Log files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    LogData data = await presistence.LoadLogFile(dialog.FileName);

                    garden.LoadFromMapData(data.mapData);


                    GameCanvas.Children.Clear();
                    DrawGrid();

                    for (int i = 0; i < garden.Width; i++)
                    {
                        for (int j = 0; j < garden.Height; j++)
                        {
                            Node node = garden.gardenFields[i, j];
                            UIElement elem = null;

                            switch (node.Type)
                            {
                                case Node.NodeType.Obstacle:
                                    elem = new Rectangle { Fill = Brushes.Blue, Width = cellSize, Height = cellSize };
                                    node.Type = Node.NodeType.Obstacle;
                                    break;
                                case Node.NodeType.Food:
                                    elem = new Rectangle { Fill = Brushes.Yellow, Width = cellSize, Height = cellSize };
                                    node.FoodCapacity = configData.FoodCapacity; 
                                    node.Type = Node.NodeType.Food;
                                    garden.AddFood(node);
                                    break;
                                case Node.NodeType.Nest:
                                    elem = new Rectangle { Fill = Brushes.Brown, Width = cellSize, Height = cellSize };
                                    isAntNestPlaced = true;
                                    nestCoord = new Point(i, j);
                                    node.Type = Node.NodeType.Nest;
                                    break;
                                case Node.NodeType.Empty:
                                    break;
                            }

                            if (elem != null)
                            {
                                Canvas.SetLeft(elem, i * cellSize);
                                Canvas.SetTop(elem, j * cellSize);
                                GameCanvas.Children.Add(elem);
                            }
                        }
                    }


                    simulationLogData = data;

                    AntCountSlider.Value = data.colonySize;

                    MessageBox.Show("Log file loaded successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while loading the log file." + ex.Message);
                }
            }
        }

        public async void Config_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Config files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    ConfigData config = await presistence.LoadConfigFile(dialog.FileName);

                    configData = config;

                    MessageBox.Show($"Configuration loaded successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while loading the configuration file: " + ex.Message);
                }
            }
        }

        private void StartSimulationButton_Click(object sender, RoutedEventArgs e)
        {
            bool nestFound = false;

            for (int i = 0; i < garden.Width; i++)
            {
                for (int j = 0; j < garden.Height; j++)
                {
                    if (garden.gardenFields[i, j].Type == Node.NodeType.Nest)
                    {
                        nestFound = true;
                        int antCount = (int)AntCountSlider.Value;

                        if (simulationLogData != null && simulationLogData.Ants != null && simulationLogData.Ants.Count > 0)
                        {
                            simulation.Initialize(garden, antCount, i, j);
                            simulation.LoadAntsFromLog(simulationLogData.Ants); 
                        }
                        else
                        {
                            simulation = new Simulation(presistence, configData, garden, antCount, i, j);
                        }

                        var ants = simulation.GetAnts();

                        antEllipses.Clear();
                        foreach (var ant in ants)
                        {
                            Ellipse antEllipse = new Ellipse
                            {
                                Fill = Brushes.Black,
                                Width = antSize,
                                Height = antSize
                            };
                            GameCanvas.Children.Add(antEllipse);
                            Canvas.SetLeft(antEllipse, ant.X * cellSize + (cellSize - antSize) / 2);
                            Canvas.SetTop(antEllipse, ant.Y * cellSize + (cellSize - antSize) / 2);

                            Canvas.SetZIndex(antEllipse, 2);

                            antEllipses.Add(antEllipse);
                        }

                        StartSimulationLoop();
                        return;
                    }
                }
            }

            if (!nestFound)
                MessageBox.Show("Please place the ant nest on the map first!");

        }

        private void StartSimulationLoop()
        {
            InitializePheromonOverlays();
            simulationTimer = new DispatcherTimer();
            simulationTimer.Interval = TimeSpan.FromMilliseconds(100); 
            simulationTimer.Tick += new EventHandler(Timer_Tick);
            simulationTimer.IsEnabled = true;
            simulationTimer.Start();

            isSimulationRunning = true;
            isPaused = false;
            PauseResumeButton.IsEnabled = true;
            PauseResumeButton.Content = "Pause";
            ConfigButton.IsEnabled = false;
            LoadButton.IsEnabled = false;
            ForwardButton.IsEnabled = false;
            BackwardButton.IsEnabled = false;
            ObsCircleButton.IsEnabled = false;
            ObsSquareButton.IsEnabled = false;
            ObsRectangleButton.IsEnabled = false;
            ObsVerticalLineButton.IsEnabled = false;
            AntNestButton.IsEnabled = false;
            FoodButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
            AntCountSlider.IsEnabled = false;
            TogglePheromonesButton.IsEnabled = true;
            FasterButton.IsEnabled = true;
            SlowerButton.IsEnabled = true;
        }
        
        private void RemoveFoodAt(int x, int y)
        {
            if (foodVisuals.TryGetValue((x, y), out var rect))
            {
                GameCanvas.Children.Remove(rect);
                foodVisuals.Remove((x, y));
            }

            if (x >= 0 && x < garden.Width && y >= 0 && y < garden.Height)
            {
                garden.gardenFields[x, y].Type = Node.NodeType.Empty;
                garden.gardenFields[x, y].FoodCapacity = 0;
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if(!isPaused)
            {
                simulation.Step();

                var ants = simulation.GetAnts();
                if(showPheromones)
                {
                    UpdatePheromoneVisualization();

                }

                for (int i = 0; i < ants.Count; i++)
                {
                    var ant = ants[i];
                    var ellipse = antEllipses[i];

                    if (ants[i].carryingFood)
                    {
                        ellipse.Fill = Brushes.Brown;
                    }
                    else
                    {
                        ellipse.Fill = Brushes.Black;
                    }

                    Canvas.SetLeft(ellipse, ant.X * cellSize + (cellSize - antSize) / 2);
                    Canvas.SetTop(ellipse, ant.Y * cellSize + (cellSize - antSize) / 2);
                }
            }
           


        }

        private void InitializePheromonOverlays()
        {
            pheromoneRectangles = new Rectangle[garden.Width, garden.Height];

            for(int i = 0; i < garden.Width; i++)
            {
                for(int j = 0; j < garden.Height; j++)
                {
                    var rect = new Rectangle
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Fill = new SolidColorBrush(Colors.Red),
                        Opacity = 0,
                        Tag = "Pheromone"
                    };

                    Canvas.SetLeft(rect, i * cellSize);
                    Canvas.SetTop(rect, j * cellSize);
                    GameCanvas.Children.Add(rect);
                    Canvas.SetZIndex(rect, -1);

                    pheromoneRectangles[i, j] = rect;
                    garden.gardenFields[i, j].LastRenderedPheromone = 0;
                }
            }
           
        }

        private void UpdatePheromoneVisualization()
        {


            double maxPheromone = 0.1;
            for (int i = 0; i < garden.Width; i++)
            {
                for (int j = 0; j < garden.Height; j++)
                {
                    maxPheromone = Math.Max(maxPheromone, garden.gardenFields[i, j].Pheromone);
                }
            }

            for (int i = 0; i < garden.Width; i++)
            {
                for (int j = 0; j < garden.Height; j++)
                {
                    Node node = garden.gardenFields[i, j];
                    var rect = pheromoneRectangles[i, j];

                    if (node.Pheromone <= 0.1)
                    {
                        rect.Opacity = 0;
                        continue;
                    }

                    double diff = Math.Abs(node.Pheromone - node.LastRenderedPheromone);
                    if (diff < 0.01)
                        continue;

                    node.LastRenderedPheromone = node.Pheromone;

                    double normalized = Math.Log(node.Pheromone + 1) / Math.Log(maxPheromone + 1);
                    normalized = Math.Clamp(normalized, 0, 1);

                    double smooth = normalized * normalized * (3 - 2 * normalized);

                    double opacity = Math.Max(smooth, 0.35);

                    Color low = Color.FromRgb(255, 170, 170);  
                    Color high = Color.FromRgb(200, 0, 0);     

                    Color col = InterpolateColor(low, high, smooth);
                    rect.Fill = new SolidColorBrush(col);
                    rect.Opacity = opacity;
                }
            }
        }

        private Color InterpolateColor(Color a, Color b, double t)
        {
            byte r = (byte)(a.R + (b.R - a.R) * t);
            byte g = (byte)(a.G + (b.G - a.G) * t);
            byte b2 = (byte)(a.B + (b.B - a.B) * t);
            return Color.FromRgb(r, g, b2);
        }

        private void GameCanvas_MouseMove(object sender, MouseEventArgs e)
        {

            if (activeButton == ButtonType.None)
                return;

            Point mousePos = e.GetPosition(GameCanvas);


            int cellX = (int)(mousePos.X / cellSize);
            int cellY = (int)(mousePos.Y / cellSize);

            var (w, h) = GetElementCellSize(previewObject);

            bool inside =
                cellX >= 0 && cellX + w <= garden.Width &&
                cellY >= 0 && cellY + h <= garden.Height;

            if (!inside)
            {
                if (previewObject != null)
                    previewObject.Visibility = Visibility.Hidden;

                return;
            }

            if (previewObject != null)
                previewObject.Visibility = Visibility.Visible;

            if (previewObject != null && previewType != activeButton)
            {
                GameCanvas.Children.Remove(previewObject);
                previewObject = null;
                previewType = ButtonType.None;
            }
            
            if (previewObject == null)
            {
                if (objectStorage.TryGetValue(activeButton, out var createObject))
                {
                    previewType = activeButton;
                    previewObject = createObject();
                    previewObject.Opacity = 0.5;
                    GameCanvas.Children.Add(previewObject);
                }
            }


            Canvas.SetLeft(previewObject, cellX * cellSize);
            Canvas.SetTop(previewObject, cellY * cellSize);


        }

        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

            if (activeButton == ButtonType.None || previewObject == null || previewObject.Visibility == Visibility.Hidden)
                return;


            if (previewObject != null)
            {
               
                UIElement newObject = objectStorage[activeButton]();
                newObject.Opacity = 1;

                
                double left = Canvas.GetLeft(previewObject);
                double top = Canvas.GetTop(previewObject);

                int cellX = (int)(left / cellSize);
                int cellY = (int)(top / cellSize);

                var(w, h) = GetElementCellSize(previewObject);
                if (cellX < 0 || cellY < 0 || cellX + w > garden.Width || cellY + h > garden.Height)
                    return;


                if (cellX >= 0 && cellX < garden.Width && cellY >= 0 && cellY < garden.Height)
                {
                    Node field = garden.gardenFields[cellX, cellY];

                    switch(activeButton)
                    {
                        case ButtonType.SquareObstacle:
                            field.Type = Node.NodeType.Obstacle;
                            break;
                        case ButtonType.RectangleObstacle:
                            PlaceRectangle(cellX, cellY);
                            break;
                        case ButtonType.VerticalObstacle:
                            PlaceVerticalLine(cellX, cellY);
                            break;
                        case ButtonType.CircleObstacle:
                            PlaceCircle(cellX, cellY);
                            break;
                        case ButtonType.Food:
                            field.Type = Node.NodeType.Food;
                            field.FoodCapacity = 1000;
                            garden.AddFood(field);
                            Rectangle foodRect = new Rectangle
                            {
                                Fill = Brushes.Yellow,
                                Width = cellSize,
                                Height = cellSize,
                                Opacity = 1
                            };
                            Canvas.SetLeft(foodRect, cellX * cellSize);
                            Canvas.SetTop(foodRect, cellY * cellSize);
                            Canvas.SetZIndex(foodRect, 1);
                            GameCanvas.Children.Add(foodRect);


                            foodVisuals[(cellX, cellY)] = foodRect;

                            field.FoodDepleted += (s, e) =>
                            {
                                Dispatcher.Invoke(() => RemoveFoodAt(cellX, cellY));
                            };
                            break;

                        case ButtonType.AntNest:
                            if(!isAntNestPlaced)
                            {
                                field.Type = Node.NodeType.Nest;
                                nestCoord.X = cellX;
                                nestCoord.Y = cellY;
                                isAntNestPlaced = true;
                            }
                            else
                            {
                                return;
                            }
                            break;
                        default: break;
                    }
                    
                }
                if (activeButton != ButtonType.Food)
                {
                    Canvas.SetLeft(newObject, left);
                    Canvas.SetTop(newObject, top);
                    GameCanvas.Children.Add(newObject);
                }

            }

        }

        private (int widthCells, int heightCells) GetElementCellSize(UIElement elem)
        {
            if (elem is Rectangle r)
            {
                return ((int)(r.Width / cellSize), (int)(r.Height / cellSize));
            }
            else if (elem is Canvas c)
            {
                return ((int)(c.Width / cellSize), (int)(c.Height / cellSize));
            }

            return (0, 0);
        }

        private void PlaceRectangle(int x, int y)
        {
            Rectangle rect = objectStorage[ButtonType.RectangleObstacle]() as Rectangle;
            int widthInCells = (int)(rect.Width / cellSize);
            int heightInCells = (int)(rect.Height / cellSize);

            for (int dx = 0; dx < widthInCells; dx++)
            {
                for (int dy = 0; dy < heightInCells; dy++)
                {
                    int cellX = x + dx;
                    int cellY = y + dy;

                    if (cellX >= 0 && cellX < garden.Width && cellY >= 0 && cellY < garden.Height)
                    {
                        garden.gardenFields[cellX, cellY].Type = Node.NodeType.Obstacle;
                    }
                }
            }
        }

        private void PlaceVerticalLine(int x, int y)
        {
            Rectangle rect = objectStorage[ButtonType.VerticalObstacle]() as Rectangle;
            int widthInCells = (int)(rect.Width / cellSize);
            int heightInCells = (int)(rect.Height / cellSize);

            for (int dx = 0; dx < widthInCells; dx++)
            {
                for (int dy = 0; dy < heightInCells; dy++)
                {
                    int cellX = x + dx;
                    int cellY = y + dy;

                    if (cellX >= 0 && cellX < garden.Width && cellY >= 0 && cellY < garden.Height)
                    {
                        garden.gardenFields[cellX, cellY].Type = Node.NodeType.Obstacle;
                    }
                }
            }
        }

        private void PlaceCircle(int x, int y)
        {
            int diameterCells = 6; 
            double radius = (diameterCells - 1) / 2.0;

            for (int cx = 0; cx < diameterCells; cx++)
            {
                for (int cy = 0; cy < diameterCells; cy++)
                {
                    double dx = cx - radius;
                    double dy = cy - radius;
                    if (dx * dx + dy * dy <= radius * radius + 0.25)
                    {
                        int cellX = x + cx;
                        int cellY = y + cy;
                        if (cellX >= 0 && cellX < garden.Width && cellY >= 0 && cellY < garden.Height)
                        {
                            garden.gardenFields[cellX, cellY].Type = Node.NodeType.Obstacle;
                        }
                    }
                }
            }
        }

        private void RemoveButtonHighlights()
        {
            ObsSquareButton.Background = Brushes.LightGray;
            ObsRectangleButton.Background = Brushes.LightGray;
            ObsCircleButton.Background = Brushes.LightGray;
            ObsVerticalLineButton.Background = Brushes.LightGray;

            AntNestButton.Background = Brushes.LightGray;
            FoodButton.Background = Brushes.LightGray;

        }
    }
}