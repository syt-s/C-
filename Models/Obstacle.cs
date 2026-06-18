using System.Drawing;

namespace SnakeGame
{
    public class Obstacle
    {
        public Point Position { get; set; }
        public Obstacle(Point pos)
        {
            Position = pos;
        }
    }
}