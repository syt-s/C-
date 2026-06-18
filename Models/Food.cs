using System;
using System.Drawing;

namespace SnakeGame
{
    public class Food
    {
        public Point Position { get; set; }
        private readonly Random _rand = new Random();
        private readonly int _maxX;
        private readonly int _maxY;

        public Food(int maxX, int maxY)
        {
            _maxX = maxX;
            _maxY = maxY;
            Generate();
        }

        public void Generate()
        {
            Position = new Point(_rand.Next(0, _maxX), _rand.Next(0, _maxY));
        }
    }
}