using FirstDungeonMap.Core.Game;

namespace FirstDungeonMap.Core.Maps;

public class DungeonMap
{
    private readonly char[,] fields;
    public int Width => fields.GetLength(1);
    public int Height => fields.GetLength(0);

    public DungeonMap(int width = 10, int height = 10)
    {
        width = Math.Max(width, 3);
        height = Math.Max(height, 3);

        fields = new char[height, width];

        for (int y=0; y<Height; y++)
        for (int x=0; x<Width; x++)
            fields[y, x] = IsInside(x, y)? '#' : '.';
    }

    public static void Print(DungeonGame game)
    {
        for (int y = 0; y < game.Map.Height; y++)
        {
            for (int x = 0; x < game.Map.Width; x++)
            {
                bool isPlayer = x == game.Player.X && y == game.Player.Y;
                Console.Write(isPlayer ? '@' : game.Map.GetField(x, y));
            }
            Console.WriteLine();
        }
    }

    public static char[,] Create(int width, int height)
    {
        char[,] map = new char[height, width];
        if(width < 3 || height < 3){
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Wymiary szerokość={width} i wysokość={height} mapy są za małe.");
            Console.ResetColor();
            return map;
        }
        const char wall = '#';
        const char floor = '.';

        for(int row=0; row<height; row++){
            for(int col=0; col<width; col++){
                if(row==0 || row==height-1 || col==0 || col==width-1){
                    map[row, col] = wall;
                } else {
                    map[row, col] = floor;
                }
            }
        }
        return map;
    }

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }
    public char GetField(int x, int y)
    {
        return IsInside(x, y) ? fields[y, x] : '#';
    }

    public void SetField(int x, int y, char symbol)
    {
        if (IsInside(x, y))
            fields[y, x] = symbol;
    }
    public bool IsInside(int x, int y)
    {
        // TODO: sprawdź cztery granice przed odczytem map[y, x].
        return 0 <= x && x < Width && 0 <= y && y < Height;
    }

    public bool IsWalkable(int x, int y)
    {
        return IsInside(x, y) && fields[y, x] != '#';
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        int count=0;
        for(int row=0; row<map.GetLength(0); row++){
            for(int col=0; col<map.GetLength(1); col++){
                if(map[row, col] == symbol){
                    count++;
                }
            }
        }
        return count;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        foundX = -1;
        foundY = -1;
        for(int row=0; row<map.GetLength(0); row++){
            for(int col=0; col<map.GetLength(1); col++){
                if(map[row, col] == symbol){
                    foundY = row;
                    foundX = col;
                    return true;
                }
            }
        }
        return false;
    }
}
