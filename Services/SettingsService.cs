using System.Text.Json;
// using System.Text.Json.Serialization;

namespace RoverDemo.Services
{
  public class SettingsService
  {
    private static readonly Lazy<SettingsService> _instance = new Lazy<SettingsService>(() => LoadSettings());

    public static SettingsService Instance => _instance.Value;
    public int MapWidth { get; init; }
    public int ObstacleCount { get; init; }

    private static SettingsService LoadSettings()
    {
      const string filePath = "settings.json";
      if (!File.Exists(filePath))
      {
        Console.WriteLine($"Settings file not found, {filePath}");
        return new SettingsService
        {
          MapWidth = 20,
          ObstacleCount = 15
        };
      }

      string json = File.ReadAllText(filePath);
      SettingsService? settings = JsonSerializer.Deserialize<SettingsService>(json);

      if (settings == null)
      {
        Console.WriteLine("Failed to parse settings file");
        return new SettingsService
        {
          MapWidth = 20,
          ObstacleCount = 15
        };
      }

      return settings;
    }

  }
}