using RoverDemo.Models;
using RoverDemo.Models.Enums;
using RoverDemo.Services;

namespace RoverDemo.Utils
{
  public static class UserInputUtils
  {

    public static void CollectRoverStartingOrientedPosition(in OrientedPosition roverOrientedPosition)
    {
      Console.WriteLine("Inserisci le coordinate del rover, inserisci una riga vuota per un valore casuale...");

      int x = CollectCoordinate("x");
      int y = CollectCoordinate("y");
      Direction direction = CollectDirection();

      roverOrientedPosition.x = x;
      roverOrientedPosition.y = y;
      roverOrientedPosition.Direction = direction;
    }

    static int CollectCoordinate(string coordinateName)
    {
      int? coordinate = null;
      do
      {
        Console.Write($"{coordinateName}: ");
        string? rawCoordinate = Console.ReadLine();
        if (string.IsNullOrEmpty(rawCoordinate))
        {
          coordinate = RandomService.Instance.R.Next(SettingsService.Instance.MapWidth);
          Console.WriteLine(coordinate);
        }
        else
        {
          coordinate = ToValidCoordinate(rawCoordinate);
        }

        if (coordinate == null)
        {
          Console.WriteLine("inserisci un numero intero");
        }
      } while (coordinate == null);

      return (int)coordinate;
    }

    static int? ToValidCoordinate(string? rawCoordinate)
    {
      if (int.TryParse(rawCoordinate, out int coordinate))
      {
        return MapService.NormalizeCoordinate(coordinate);
      }
      return null;
    }

    static Direction CollectDirection()
    {
      Direction? direction = null;
      Console.WriteLine("Inserisci la direzione in cui è rivolto (N = nord, E = est, S = sud, O = ovest)...");
      do
      {
        char rawDirection = Console.ReadKey().KeyChar;
        if (rawDirection == '\r')
        {
          direction = (Direction)RandomService.Instance.R.Next(4);
          Console.Write(direction);
        }
        else
        {
          direction = ToDirection(rawDirection);
          if (direction == null)
          {
            Console.WriteLine("\nInserisci in valore valido (N = nord, E = est, S = sud, O = ovest)");
          }
        }
      } while (direction == null);
      Console.WriteLine("");
      return (Direction)direction;
    }

    static Direction? ToDirection(char rawDirection) =>
      char.ToUpperInvariant(rawDirection) switch
      {
        'N' => Direction.N,
        'E' => Direction.E,
        'S' => Direction.S,
        'O' => Direction.O,
        _ => null
      };

    public static void CollectMovementInstructions(out char[] movementInstructions)
    {
      Console.WriteLine("Scrivi un comando e premi Invio...\n(inserisci una riga vuota per uscire)");
      string? instructions = Console.ReadLine();
      movementInstructions = ClearInput(instructions);
    }

    static char[] ClearInput(in string? rawInput)
    {
      if (string.IsNullOrEmpty(rawInput)) { return []; }
      char[] inputArr = rawInput.ToCharArray();
      return [.. inputArr.Where("wasd".Contains)];
    }

  }

}


