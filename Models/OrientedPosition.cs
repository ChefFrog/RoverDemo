using RoverDemo.Models.Enums;

namespace RoverDemo.Models
{
  public class OrientedPosition : Position
  {
    public OrientedPosition() { }
    public OrientedPosition(int _x, int _y, Direction _direction)
    {
      x = _x;
      y = _y;
      Direction = _direction;
    }

    public Direction Direction = Direction.N;
  }
}