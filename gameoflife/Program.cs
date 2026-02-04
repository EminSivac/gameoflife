namespace gameoflife
{
    internal class Program
    {
        static int _Speed = 500;

        static void Main(string[] args)
        {
            //int[,] grid = new int[15, 15];
            //Glider Test
            //   X  Y
            //grid[3, 1] = 1;
            //grid[3, 2] = 1;
            //grid[3, 3] = 1;
            //grid[2, 3] = 1;
            //grid[1, 2] = 1;

            //for (int i = 0; i < grid.GetLength(0); i++)
            //{
            //    for (int j = 0; j < grid.GetLength(1); j++)
            //    {
            //        Random rdm = new Random();
            //        grid[i, j] = rdm.Next(0, 2);
            //    }
            //}


            int[,] grid =
            {
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,1,0,0,0,0,0,0},
                {0,0,1,1,1,0,0,0,0,0},
                {0,0,0,1,1,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0},
            };


            while (true)
            {
                ShowArray(grid);
                grid = NextMove(grid);
                Thread.Sleep(_Speed);
            }
        }

        static void ShowArray(int[,] grid)
        {
            Console.Clear();

            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    if (grid[i, j] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("██");
                    }
                    else
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }

            Console.ResetColor();
        }


        static int[,] NextMove(int[,] grid)
        {
            int[,] newGrid = new int[grid.GetLength(0), grid.GetLength(1)]; ;

            int state = 0;

            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    int neighbors = AliveAround(grid, i, j);

                    state = 0;

                    if (grid[i, j] == 1)
                    {
                        if (neighbors == 2 || neighbors == 3)
                            state = 1;
                    }
                    else
                    {
                        if (neighbors == 3)
                            state = 1;
                    }

                    newGrid[i,j] = state;
                }
            }

            ShowArray(newGrid);

            return newGrid;
        }

        static int AliveAround(int[,] grid, int x, int y)
        {
            int cellAlive = 0;

            for (int i = x-1; i < x+2; i++)
            {
                if (i < 0 || i > grid.GetLength(0)-1) continue;

                for (int j = y-1; j < y+2; j++)
                {
                    if (j < 0 || j > grid.GetLength(1)-1) continue;
                    if (grid[i, j] == 1 && !(i == x && j == y)) cellAlive++;
                }
            }

            return cellAlive;
        }
    }
}
