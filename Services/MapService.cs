using RoverDemo.Models;

namespace RoverDemo.Services
{
  public class MapService
  {
    private static readonly Lazy<MapService> _instance = new(() => new MapService());

    private MapService() { }

    public static MapService Instance => _instance.Value;

    private int[][]? worldMap = null;

    public void PrintWorldMap(in OrientedPosition roverPosition)
    {
      if (worldMap == null)
      {
        GenerateEmptyMap();
        AddObstacles();
      }

      PrintHorizontalBorder();
      // SIC
      for (int y = worldMap.Length - 1; y >= 0; y--)
      {
        Console.Write("| ");
        for (int x = 0; x < worldMap[y].Length; x++)
        {
          string consoleOutput = (y == roverPosition.y && x == roverPosition.x)
            ? roverPosition.Direction.ToString()
            : worldMap[y][x] == 1 ? "#" : ".";
          Console.Write(consoleOutput);
        }
        Console.Write(" |\n");
      }
      PrintHorizontalBorder();
    }

    void GenerateEmptyMap() // nice-to-have, SparseArray 
    {
      int mapWidth = SettingsService.Instance.MapWidth;
      worldMap = new int[mapWidth][];
      for (int y = 0; y < mapWidth; y++)
      {
        worldMap[y] = new int[mapWidth];
      }
    }

    void AddObstacles()
    {
      for (int i = 0; i < SettingsService.Instance.ObstacleCount; i++)
      {
        Position obstaclePosition = RandomService.Instance.GenerateRandomPosition();
        worldMap[obstaclePosition.y][obstaclePosition.x] = 1;
      }
    }

    void PrintHorizontalBorder()
    {
      Console.Write("+-");
      for (int x = 0; x < worldMap[0].Length; x++)
      {
        Console.Write("-");
      }
      Console.Write("-+\n");
    }

    public static int NormalizeCoordinate(int coordinate)
    {
      int mapWidth = SettingsService.Instance.MapWidth;
      while (coordinate < 0) { coordinate += mapWidth; }
      return coordinate %= mapWidth;
    }

    public bool IsObstacle(Position position)
    {
      return worldMap[position.y][position.x] != 0;
    }

  }
}