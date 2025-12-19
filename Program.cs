using Raylib_cs;
using Entities;

namespace HelloWorld;

internal static class Program
{
    static int MAX_SIZE = 1024;

    // STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    [STAThread]
    public static void Main()
    {
        Span<EntityItem> entities = stackalloc EntityItem[MAX_SIZE];

        // first entry has special index 0, the nil position
        entities[0] = new(0);
        entities[1] = new(1) { Pos = new() { X = 100, Y = 200 } };

        var walker = new RandomWalker(seed: 12345);

        Raylib.InitWindow(800, 480, "Hello World");
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.White);

            Raylib.DrawText("Hello, world!", 12, 12, 20, Color.Black);

            foreach (ref EntityItem e in entities)
            {
                if (e.I == 0) continue;

                walker.Step(ref e);
                Raylib.DrawCircle(e.Pos.X, e.Pos.Y, 5, Color.Black);
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}