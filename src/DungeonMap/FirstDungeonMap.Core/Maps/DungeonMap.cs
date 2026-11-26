namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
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

    public static bool IsInside(char[,] map, int x, int y)
    {
        // TODO: sprawdź cztery granice przed odczytem map[y, x].
        return 0 <= x && x < map.GetLength(0) && 0 <= y && y < map.GetLength(1);
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        return IsInside(map, x, y) && map[y, x] != '#';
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
