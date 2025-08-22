
using System.Diagnostics;
using System.Numerics;
using Raylib_cs;


namespace Program
{
  class Tile
  {
    private bool isVisited = false;
    private bool isEnd = false;
    private bool isStart = false;
    private bool isObs = false;

    private bool isFinalPath = false;

    public bool IsObs
    {
      get { return isObs; }
    }


    public void ClearData()
    {
      isVisited = false;
      isObs = false;
      isEnd = false;
      isStart = false;
      isFinalPath = false;
    }

    public void MakeFinalPath()
    {
      ClearData();
      isFinalPath = true;
    }

    public Color currentColor
    {
      get
      {
        if (isVisited)
        {
          return Color.Blue;
        }
        if (isObs)
        {
          return Color.Black;
        }
        if (isEnd)
        {
          return Color.Red;
        }
        if (isStart)
        {
          return Color.Green;
        }
        if (isFinalPath)
        {
          return Color.Orange;
        }
        return Color.White;
      }
    }
    public void MakeObs()
    {
      ClearData();
      isObs = true;
    }

    public void MakeStart()
    {
      ClearData();
      isStart = true;
    }
    public void MakeEnd()
    {
      ClearData();
      isEnd = true;
    }

    public void MakeVisited()
    {
      if (!isStart && !isEnd && !isObs)
      {
        isVisited = true;
      }
    }
  }

  class Program
  {


    static double ratio = 1080 / (double)1920;
    static int width = 1700;
    static int height = (int)(ratio * width);
    static int fps = 60;
    static int cellWidth = 20;

    static int numbVer = height / cellWidth;
    static int numbHor = width / cellWidth;

    static bool startLocated = false;
    static bool endLocated = false;

    static Tile[,] gridTiles = new Tile[numbHor, numbVer];

    static Vector2 startPos = new Vector2(-5, -5);
    static Vector2 endPos = new Vector2(-5, -5);


    public static void Main()
    {

      for (int x = 0; x < numbHor; x++)
      {
        for (int y = 0; y < numbVer; y++)
        {
          gridTiles[x, y] = new Tile();
        }
      }

      Raylib.InitWindow(width, height, "Test");

      Raylib.SetTargetFPS(fps);

      Console.WriteLine(numbVer);
      Console.WriteLine(numbHor);

      while (!Raylib.WindowShouldClose())
      {

        Raylib.ClearBackground(Color.White);
        Raylib.DrawText(startLocated ? "Placing START" : endLocated ? "Placing END" : "Placing WALLS", 10, 10, 20, Color.DarkGray);

        Raylib.BeginDrawing();

        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {

          int xInd = Raylib.GetMouseX() / cellWidth;
          int yInd = Raylib.GetMouseY() / cellWidth;
          bool isInside = xInd >= 0 && xInd < numbHor && yInd >= 0 && yInd < numbVer;
          if (isInside)
          {
            if (startLocated)
            {
              if (startPos.X > 0 && startPos.Y > 0)
              {
                gridTiles[(int)startPos.X, (int)startPos.Y].ClearData();
              }
              gridTiles[xInd, yInd].MakeStart();
              startPos = new Vector2(xInd, yInd);
            }
            else if (endLocated)
            {
              if (endPos.X > 0 && endPos.Y > 0)
              {
                gridTiles[(int)endPos.X, (int)endPos.Y].ClearData();
              }
              gridTiles[xInd, yInd].MakeEnd();
              endPos = new Vector2(xInd, yInd);
            }
            else
            {
              gridTiles[xInd, yInd].MakeObs();
            }
          }
        }

        if (Raylib.IsMouseButtonDown(MouseButton.Right))
        {
          int xInd = Raylib.GetMouseX() / cellWidth;
          int yInd = Raylib.GetMouseY() / cellWidth;
          bool isInside = xInd >= 0 && xInd < numbHor && yInd >= 0 && yInd < numbVer;
          if (isInside)
          {
            gridTiles[xInd, yInd].ClearData();
          }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.S))
        {
          startLocated = !startLocated;
          endLocated = false;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.E))
        {
          endLocated = !endLocated;
          startLocated = false;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
          Thread thread = new Thread(() =>
          {
            AStar();
          });
          thread.Start();
        }

        DrawGrid();

        Raylib.EndDrawing();

      }
      Raylib.CloseWindow();
    }

    private static void DrawGrid()
    {
      int dx = 0;
      int dy = 0;

      for (int x = 0; x < numbHor; x++)
      {
        for (int y = 0; y < numbVer; y++)
        {
          Raylib.DrawRectangle(x * cellWidth, y * cellWidth, cellWidth, cellWidth, gridTiles[x, y].currentColor);
        }
      }
      for (int i = 0; i < numbHor; i++)
      {
        dy = 0;
        for (int j = 0; j < numbVer; j++)
        {
          Raylib.DrawRectangleLines(dx, dy, cellWidth, cellWidth, Color.Black);
          dy += cellWidth;
        }
        dx += cellWidth;
      }
    }

    private static int h(Vector2 v1, Vector2 v2)
    {
      return (int)(Math.Abs(v1.X - v2.X) + Math.Abs(v1.Y - v2.Y));
    }

    private static List<Vector2> GetNeighbors(Vector2 pos)
    {
      List<Vector2> neighbors = new List<Vector2>();
      int x = (int)pos.X;
      int y = (int)pos.Y;

      Vector2[] directions = new Vector2[]
      {
        new Vector2(0, 1),
        new Vector2(1, 0),
        new Vector2(0, -1),
        new Vector2(-1, 0)
      };

      foreach (Vector2 dir in directions)
      {
        int nx = x + (int)dir.X;
        int ny = y + (int)dir.Y;

        if (nx >= 0 && ny >= 0 && nx < numbHor && ny < numbVer)
        {
          if (!gridTiles[nx, ny].IsObs)
          {
            neighbors.Add(new Vector2(nx, ny));
          }
        }
      }

      return neighbors;
    }

    private static void ReconstructPath(Dictionary<Vector2, Vector2> cameFrom, Vector2 current)
    {
      while (cameFrom.ContainsKey(current))
      {
        current = cameFrom[current];
        if (current != startPos)
        {
          gridTiles[(int)current.X, (int)current.Y].MakeFinalPath();
        }
        Thread.Sleep(10);
      }
    }

    private static void AStar()
    {
      var openSet = new PriorityQueue<Vector2, float>();
      var cameFrom = new Dictionary<Vector2, Vector2>();
      var gScore = new Dictionary<Vector2, float>();
      var fScore = new Dictionary<Vector2, float>();

      openSet.Enqueue(startPos, 0);
      gScore[startPos] = 0;
      fScore[startPos] = h(startPos, endPos);

      while (openSet.Count > 0)
      {
        Vector2 current = openSet.Dequeue();

        if (current == endPos)
        {
          ReconstructPath(cameFrom, current);
          return;
        }

        foreach (Vector2 neighbor in GetNeighbors(current))
        {
          float tentativeGScore = gScore[current] + 1;

          if (!gScore.ContainsKey(neighbor) || tentativeGScore < gScore[neighbor])
          {
            cameFrom[neighbor] = current;
            gScore[neighbor] = tentativeGScore;
            fScore[neighbor] = tentativeGScore + h(neighbor, endPos);

            if (!openSet.UnorderedItems.Any(i => i.Element == neighbor))
            {
              openSet.Enqueue(neighbor, fScore[neighbor]);
            }
          }
        }

        if (current != startPos && current != endPos)
        {
          gridTiles[(int)current.X, (int)current.Y].MakeVisited();
        }

        Thread.Sleep(5);
      }

      Console.WriteLine("No path found");
    }
  }
}
