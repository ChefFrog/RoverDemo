using RoverDemo.Models;

namespace RoverDemo.Services
{
  public class RandomService
  {
    private static readonly Lazy<RandomService> _instance = new(() => new RandomService());

    private RandomService() { }

    public static RandomService Instance => _instance.Value;

    public readonly Random R = new();

    public Position GenerateRandomPosition()
    {
      return new Position
      {
        x = R.Next(SettingsService.Instance.MapWidth),
        y = R.Next(SettingsService.Instance.MapWidth)
      };
    }
  }
}