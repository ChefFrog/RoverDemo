using RoverDemo.Models;
using RoverDemo.Services;

namespace RoverDemo.Utils
{
  public static class StartUpUtils
  {
    public static void StartUp(in OrientedPosition roverOrientedPosition)
    {
      Console.WriteLine("Benvenuto in RoverDemo!");

      UserInputUtils.CollectRoverStartingOrientedPosition(in roverOrientedPosition);

      MapService.Instance.PrintWorldMap(in roverOrientedPosition);

      PrintGuide();
    }

    private static void PrintGuide()
    {
      Console.WriteLine("Usa i tasti W e S per muovere il rover avanti e indietro, usa i tasti A e D per girare a sinistra e a destra");
    }

  }
}

