using System.Data;
using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;
using FirstDungeonMap.Core;

namespace FirstDungeonMap.App;

public class Program
{
    DungeonMap map = new DungeonMap(12, 7);
    Player player = new Player("Ada", 2, 2);

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (int row=0; row<map.GetLength(0); row++) {
            for (int col=0; col<map.GetLength(1); col++)
            {
                Console.Write(map[row, col]);
            }
            Console.Write($"\n");
        }

        // TODO: wyświetl mapę wierszami za pomocą dwóch pętli.
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn. Symbol w polu x=3, y=1: '{map[1, 3]}'");
    }

    private static void Task2()
    {
        const char wall = '#';
        const char floor = '.';
        const int width = 20;
        const int height = 4;

        char[,] map = new char[height, width];

        for(int row=0; row<height; row++){
            for(int col=0; col<width; col++){
                if(row==0 || row==height-1 || col==0 || col==width-1){
                    Console.Write(wall);
                } else {
                    Console.Write(floor);
                }
            }
            Console.Write($"\n");
        }

        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        map[1, 10] = '>';
        map[4, 8] = '$';
        map[3, 3] = '#';
        map[2, 3] = '#';
        map[1, 3] = '#';

        
        MapRenderer.Print(map);
        MapRenderer.PrintLegend();
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.CreateSample();
        
        // MapRenderer.Print(map, PlayerX, PlayerY);
        // Console.WriteLine($"{map[PlayerY, PlayerX]}");
        // Console.WriteLine($"{map[1, 10]}");
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = {{ 0, 0 }, { 20, 3 }, { 10, 5 }, { -1, 2 }, { 2, -1 }, { 3, 12 }};

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            // Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(x, y)}, dostępne: {DungeonMap.IsWalkable(x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        // MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine($"Ściany: {DungeonMap.CountSymbol(map, '#')}");
        Console.WriteLine($"Podłoga: {DungeonMap.CountSymbol(map, '.')}");
        Console.WriteLine($"Skarby: {DungeonMap.CountSymbol(map, '$')}");
        int exitX;
        int exitY;
        DungeonMap.TryFindSymbol(map, '>', out exitX, out exitY);
        Console.WriteLine($"Wyjście: x={exitX}, y={exitY}");
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateSample();
        // TODO: zaprojektuj własną mapę projektu.
        // MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();
    }
}
