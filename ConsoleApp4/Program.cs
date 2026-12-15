using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                var dims = Console.ReadLine()
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse).ToArray();
                int M = dims[0];
                int N = dims[1];
                int[,] maze = new int[M, N];
                for (int i = 0; i < M; i++)
                {
                    var row = Console.ReadLine()
                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(int.Parse).ToArray();
                    for (int j = 0; j < N; j++)
                    {
                        maze[i, j] = row[j];
                    }
                }
                var start = Console.ReadLine()
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse).ToArray();
                int startX = start[0], startY = start[1];

                var finish = Console.ReadLine()
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse).ToArray();
                int endX = finish[0], endY = finish[1];
                Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
                queue.Enqueue((startX, startY));

                bool[,] visited = new bool[M, N];
                visited[startX, startY] = true;

                Dictionary<(int, int), (int, int)> parent = new Dictionary<(int, int), (int, int)>();

                int[] dx = { -1, 1, 0, 0 };
                int[] dy = { 0, 0, -1, 1 };

                bool found = false;

                while (queue.Count > 0)
                {
                    var curr = queue.Dequeue();

                    if (curr.x == endX && curr.y == endY)
                    {
                        found = true;
                        break;
                    }

                        for (int i = 0; i < 4; i++)
                    {
                        int nx = curr.x + dx[i];
                        int ny = curr.y + dy[i];

                        if (nx >= 0 && nx < M && ny >= 0 && ny < N && maze[nx, ny] == 0 && !visited[nx, ny])
                        {
                            visited[nx, ny] = true;
                            queue.Enqueue((nx, ny));
                            parent[(nx, ny)] = curr; 
                        }
                    }
                }

                if (found)
                {
                    List<(int x, int y)> path = new List<(int x, int y)>();
                    var step = (endX, endY);

                    while (step != (startX, startY))
                    {
                        path.Add(step);
                        step = parent[step];
                    }
                    path.Add((startX, startY)); 
                    path.Reverse();             

                    foreach (var p in path)
                    {
                        Console.WriteLine($"({p.x},{p.y})");
                    }
                }
                else
                {
                    Console.WriteLine("None");
                }
            }
        }
    }
}
