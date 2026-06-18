using System;
using System.Collections.Generic;
using System.Drawing;

namespace SnakeGame
{
    public class Snake
    {
        public List<Point> Body { get; }
        public Direction Direction { get; set; }

        public Snake()
        {
            Body = new List<Point>
            {
                new Point(5,5),
                new Point(4,5),
                new Point(3,5)
            };
            Direction = Direction.Right;
        }

        public void Move()
        {
            Point head = Body[0];
            Point newHead = Direction switch
            {
                Direction.Up => new Point(head.X, head.Y - 1),
                Direction.Down => new Point(head.X, head.Y + 1),
                Direction.Left => new Point(head.X - 1, head.Y),
                Direction.Right => new Point(head.X + 1, head.Y),
                _ => head
            };

            Body.Insert(0, newHead);
            Body.RemoveAt(Body.Count - 1);
        }

        public void Grow()
        {
            Body.Add(Body[Body.Count - 1]);
        }
    }
}