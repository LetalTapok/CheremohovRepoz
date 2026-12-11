using System;
using System.IO;
using System.Threading;

namespace sem_1_lab_08_map_editor
{
    public enum CellType { Ground, Wall, Water, Lava }

    public struct Position
    {
        public int X;
        public int Y;
        public Position(int x, int y) { X = x; Y = y; }
    }

    public struct Cell { public CellType Type; }
    public struct Player { public Position Position; }
    public class MapSnapshot { public Cell[,] Grid; public Position PlayerPosition; }

    public class Map
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Cell[,] Grid { get; private set; }
        public Player Player { get; set; }

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Grid = new Cell[Width, Height];
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    Grid[x, y].Type = CellType.Ground;

            Player = new Player { Position = new Position(-1, -1) };
        }

        public static Map Load(string path)
        {
            if (!File.Exists(path)) return new Map(10, 10);
            string[] lines = File.ReadAllLines(path);
            string[] size = lines[0].Split('|');
            Map map = new Map(int.Parse(size[0]), int.Parse(size[1]));

            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    char c = lines[y + 1][x];

                    // Классический switch вместо современного
                    switch (c)
                    {
                        case '#':
                            map.Grid[x, y].Type = CellType.Wall;
                            break;
                        case '~':
                        case 'W':
                            map.Grid[x, y].Type = CellType.Water;
                            break;
                        case '^':
                            map.Grid[x, y].Type = CellType.Lava;
                            break;
                        case 'P':
                            map.Grid[x, y].Type = CellType.Ground;
                            break;
                        default:
                            map.Grid[x, y].Type = CellType.Ground;
                            break;
                    }

                    if (c == 'P') map.Player = new Player { Position = new Position(x, y) };
                }
            }
            return map;
        }

        public MapSnapshot CreateSnapshot()
        {
            return new MapSnapshot
            {
                Grid = (Cell[,])Grid.Clone(),
                PlayerPosition = Player.Position
            };
        }

        public void Restore(MapSnapshot snapshot)
        {
            Grid = (Cell[,])snapshot.Grid.Clone();
            Player p = Player;
            p.Position = snapshot.PlayerPosition;
            Player = p;
        }

        public bool MovePlayer(Position position)
        {
            if (position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height)
            {
                if (Grid[position.X, position.Y].Type == CellType.Wall || Grid[position.X, position.Y].Type == CellType.Lava)
                    return false;
                Player p = Player;
                p.Position = position;
                Player = p;
                return true;
            }
            return false;
        }

        public void SetCell(int x, int y, CellType type)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height) Grid[x, y].Type = type;
        }

        public void Display()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Player.Position.X == x && Player.Position.Y == y)
                    {
                        Console.Write("P");
                        continue;
                    }

                    // Классический switch вместо современного
                    switch (Grid[x, y].Type)
                    {
                        case CellType.Wall:
                            Console.Write("#");
                            break;
                        case CellType.Water:
                            Console.Write("~");
                            break;
                        case CellType.Lava:
                            Console.Write("^");
                            break;
                        default:
                            Console.Write(".");
                            break;
                    }
                }
                Console.WriteLine();
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Map map = Map.Load("map.txt");
            MapSnapshot snapshot = null;

            while (true)
            {
                Console.Clear();
                map.Display();
                Console.WriteLine();
                Console.WriteLine("1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить/Разместить игрока");
                Console.WriteLine("4 - Создать снимок");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("6 - Создать новую карту");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string command = Console.ReadLine();
                if (command == "0") break;
                if (command == "1") continue;

                try
                {
                    if (command == "2")
                    {
                        Console.Write("Введите координату X (начиная с 1): ");
                        int x = int.Parse(Console.ReadLine()) - 1;
                        Console.Write("Введите координату Y (начиная с 1): ");
                        int y = int.Parse(Console.ReadLine()) - 1;

                        if (x < 0 || x >= map.Width || y < 0 || y >= map.Height)
                        {
                            Console.WriteLine("За границами карты!"); Thread.Sleep(1500); continue;
                        }

                        Console.WriteLine("Тип: 1-Земля, 2-Стена, 3-Вода, 4-Лава");
                        int t = int.Parse(Console.ReadLine());
                        CellType type = CellType.Ground;
                        if (t == 2) type = CellType.Wall;
                        else if (t == 3) type = CellType.Water;
                        else if (t == 4) type = CellType.Lava;

                        if (type == CellType.Wall && map.Player.Position.X == x && map.Player.Position.Y == y)
                        {
                            Console.WriteLine("Нельзя замуровать игрока в стену!"); Thread.Sleep(1500); continue;
                        }

                        map.SetCell(x, y, type);
                    }
                    else if (command == "3")
                    {
                        Console.Write("X (начиная с 1): ");
                        int x = int.Parse(Console.ReadLine()) - 1;
                        Console.Write("Y (начиная с 1): ");
                        int y = int.Parse(Console.ReadLine()) - 1;

                        if (!map.MovePlayer(new Position(x, y)))
                        {
                            Console.WriteLine("Нельзя ходить в стену/лаву или за границы!"); Thread.Sleep(1500);
                        }
                    }
                    else if (command == "4")
                    {
                        snapshot = map.CreateSnapshot();
                    }
                    else if (command == "5")
                    {
                        if (snapshot != null) map.Restore(snapshot);
                        else { Console.WriteLine("Снимок не создан!"); Thread.Sleep(1500); }
                    }
                    else if (command == "6")
                    {
                        Console.Write("Ширина: "); int w = int.Parse(Console.ReadLine());
                        Console.Write("Высота: "); int h = int.Parse(Console.ReadLine());
                        map = new Map(w, h);
                        snapshot = null;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода числа.");
                    Thread.Sleep(1500);
                }
            }
        }
    }
}