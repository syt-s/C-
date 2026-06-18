using System;
using System.Collections.Generic;
using System.Drawing;
using SnakeGame;

namespace SnakeGame.AI
{
    public class AISnakeAgent
    {
        private readonly int _maxX;
        private readonly int _maxY;
        private readonly List<Point> _obstacles;

        public AISnakeAgent(int mapWidth, int mapHeight, List<Point> obsList)
        {
            _maxX = mapWidth;
            _maxY = mapHeight;
            _obstacles = new List<Point>(obsList);
        }

        // BFS寻路获取下一步朝向
        public Direction GetAutoNextDir(Snake snake, Point foodPos)
        {
            Point head = snake.Body[0];
            Direction currentDir = snake.Direction;
            List<Point> body = new List<Point>(snake.Body);

            // 优先寻路到食物
            Point target = foodPos;
            Point? pathStep = BFS(head, target, body);
            if (pathStep.HasValue)
            {
                return GetDirByOffset(head, pathStep.Value);
            }

            // 找不到食物就找安全空位续命
            Point safeEmpty = FindSafeEmpty(head, body);
            return GetDirByOffset(head, safeEmpty);
        }

        // BFS广度优先搜索
        private Point? BFS(Point start, Point target, List<Point> body)
        {
            Queue<Point> queue = new Queue<Point>();
            HashSet<Point> visited = new HashSet<Point>();
            Dictionary<Point, Point> parentMap = new Dictionary<Point, Point>();

            queue.Enqueue(start);
            visited.Add(start);

            int[][] dirOffset = new int[][] { new[] { 0, -1 }, new[] { 0, 1 }, new[] { -1, 0 }, new[] { 1, 0 } };

            while (queue.Count > 0)
            {
                Point cur = queue.Dequeue();
                if (cur == target)
                {
                    // 回溯取第一步
                    Point back = target;
                    while (parentMap[back] != start)
                        back = parentMap[back];
                    return back;
                }

                foreach (var off in dirOffset)
                {
                    Point next = new Point(cur.X + off[0], cur.Y + off[1]);
                    if (next.X < 0 || next.X >= _maxX || next.Y < 0 || next.Y >= _maxY) continue;
                    if (visited.Contains(next)) continue;
                    if (body.Contains(next) || _obstacles.Contains(next)) continue;

                    visited.Add(next);
                    parentMap[next] = cur;
                    queue.Enqueue(next);
                }
            }
            return null;
        }

        // 找地图内安全空白格子
        private Point FindSafeEmpty(Point head, List<Point> body)
        {
            Random rand = new Random();
            List<Point> safePool = new List<Point>();
            for (int x = 0; x < _maxX; x++)
            {
                for (int y = 0; y < _maxY; y++)
                {
                    Point p = new Point(x, y);
                    if (!body.Contains(p) && !_obstacles.Contains(p))
                        safePool.Add(p);
                }
            }
            return safePool[rand.Next(safePool.Count)];
        }

        // 坐标偏移转方向枚举
        private Direction GetDirByOffset(Point head, Point next)
        {
            int dx = next.X - head.X;
            int dy = next.Y - head.Y;
            if (dy == -1) return Direction.Up;
            if (dy == 1) return Direction.Down;
            if (dx == -1) return Direction.Left;
            return Direction.Right;
        }
    }
}