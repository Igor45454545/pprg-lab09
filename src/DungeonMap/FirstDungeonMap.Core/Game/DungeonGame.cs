using FirstDungeonMap.Core;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.Core.Game;

public class DungeonGame
{
    public DungeonMap Map { get; }
    public Player Player { get; }

    public DungeonGame(DungeonMap map, Player player)
    {
        Map = map;
        Player = player;
    }
}