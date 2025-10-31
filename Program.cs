using RoverDemo.Models;
using RoverDemo.Utils;

namespace RoverDemo
{
  class Program
  {
    static void Main(string[] args)
    {
      OrientedPosition roverPosition = new();
      StartUpUtils.StartUp(in roverPosition);

      bool shouldContinue = true;
      do
      {
        UserInputUtils.CollectMovementInstructions(out char[] movementInstruction);
        if (movementInstruction.Length == 0)
        {
          Console.WriteLine("Comandi non validi");
          shouldContinue = false;
        }
        else
        {
          Console.WriteLine($"Comandi: {new String(movementInstruction)}");
          MoveRoverUtils.MoveRover(in roverPosition, movementInstruction);
        }
      } while (shouldContinue);

      Console.WriteLine("Premi un tasto per uscire...");
      char exit = Console.ReadKey().KeyChar;
    }
  }
}

