namespace FirstDungeonMap.App.UI;

public static class MapRenderer
{
    public static void Print(char[,] map, int playerX = -1, int playerY = -1)
    {
        for (int row=0; row<map.GetLength(0); row++) {
            for (int col=0; col<map.GetLength(1); col++) {
                if (row==playerY && col==playerX){
                    Console.Write('@');
                } else {
                    Console.Write(map[row, col]);
                }
            }
            Console.Write($"\n");
        }
        // TODO: renderuj mapę w konwencji map[y, x]. Gracz ma być nakładką.
        Console.WriteLine($"[Mapa {map.GetLength(1)} × {map.GetLength(0)}]");
    }

    public static void PrintLegend()
    {
        Console.WriteLine("Legenda: # ściana | . podłoga | @ gracz | > wyjście | $ skarb");
    }
}
