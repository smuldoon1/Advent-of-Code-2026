var grid = File.ReadAllLines("input.txt");

Console.WriteLine("Part 1: " + CountSquares(allowTilt: false));
Console.WriteLine("Part 2: " + CountSquares(allowTilt: true));

// A is the square's top-left-most corner, and B is the next corner clockwise: strictly to the right of A and
// on the same row (part 1) or any row below (part 2). C and D follow by rotating A->B by 90 degrees.
int CountSquares(bool allowTilt)
{
    var squares = 0;
    for (int row = 0; row < grid.Length - 1; row++)
    {
        for (int col = 0; col < grid[row].Length - 1; col++)
        {
            if (!IsTree(row, col))
            {
                continue;
            }

            // B cannot be on the last row, since C is always below it
            var lastRowB = allowTilt ? grid.Length - 2 : row;
            for (int rowB = row; rowB <= lastRowB; rowB++)
            {
                for (int colB = col + 1; colB < grid[rowB].Length; colB++)
                {
                    if (!IsTree(rowB, colB))
                    {
                        continue;
                    }

                    int rowDelta = rowB - row;
                    int colDelta = colB - col;

                    if (IsTree(rowB + colDelta, colB - rowDelta) && IsTree(row + colDelta, col - rowDelta))
                    {
                        squares++;
                    }
                }
            }
        }
    }
    return squares;
}

bool IsTree(int r, int c) => r >= 0 && r < grid.Length && c >= 0 && c < grid[r].Length && grid[r][c] == '#';
