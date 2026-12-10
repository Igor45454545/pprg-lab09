using FirstDungeonMap.Core.Maps;
namespace FirstDungeonMap.Core;
public class Player
{
    public string Name { get; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public Player(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;
    }

    public bool TryMove(int dx, int dy, DungeonMap map)
    {
        int nextX = X + dx;
        int nextY = Y + dy;

        if (!map.IsWalkable(nextX, nextY))
            return false;

        X = nextX;
        Y = nextY;
        return true;
    }
}