using RoverDemo.Models;
using RoverDemo.Models.Enums;
using RoverDemo.Services;

namespace RoverDemo.Utils
{
  public static class MoveRoverUtils
  {
    public static void MoveRover(in OrientedPosition startingPosition, char[] instructions)
    {
      foreach (char instruction in instructions)
      {
        bool isSuccess = MoveRoverOnce(in startingPosition, instruction);
        if (!isSuccess) { break; }
      }

      MapService.Instance.PrintWorldMap(in startingPosition);
      Console.WriteLine($"Coordinate: x = {startingPosition.x}, y = {startingPosition.y}, direzione = {startingPosition.Direction}");
    }

    static bool MoveRoverOnce(in OrientedPosition startingOrientedPosition, char instruction)
    {
      if ('a' == instruction || 'd' == instruction)
      {
        TurnRover(instruction, in startingOrientedPosition);
        return true;
      }

      Position? finalPosition = null;
      if ('w' == instruction)
      {
        finalPosition = FindNextPosition(in startingOrientedPosition);
      }
      if ('s' == instruction)
      {
        finalPosition = FindNextPosition(in startingOrientedPosition, true);
      }

      if (MapService.Instance.IsObstacle(finalPosition))
      {
        Console.WriteLine("Un ostacolo impedisce il movimento");
        return false;
      }

      startingOrientedPosition.x = finalPosition.x;
      startingOrientedPosition.y = finalPosition.y;
      return true;
    }

    static void TurnRover(char turn, in OrientedPosition rover)
    {
      if (turn == 'd') { rover.Direction = (Direction)((((int)rover.Direction) + 1) % 4); }
      if (turn == 'a') { rover.Direction = (Direction)((((int)rover.Direction) + 4 - 1) % 4); }
    }

    static Position FindNextPosition(in OrientedPosition startingOrientedPosition, bool isBackward = false)
    {
      Position reachedPosition = new(startingOrientedPosition.x, startingOrientedPosition.y);
      switch (isBackward ? GetOppositeDirection(startingOrientedPosition.Direction) : startingOrientedPosition.Direction)
      {
        case Direction.N:
          reachedPosition.y = MapService.NormalizeCoordinate(reachedPosition.y + 1);
          break;
        case Direction.S:
          reachedPosition.y = MapService.NormalizeCoordinate(reachedPosition.y - 1);
          break;
        case Direction.E:
          reachedPosition.x = MapService.NormalizeCoordinate(reachedPosition.x + 1);
          break;
        case Direction.O:
          reachedPosition.x = MapService.NormalizeCoordinate(reachedPosition.x - 1);
          break;
        default:
          break;
      }

      return reachedPosition;
    }

    static Direction GetOppositeDirection(Direction startingDirection)
    {
      return (Direction)(((int)startingDirection + 2) % 4);
    }

  }

}