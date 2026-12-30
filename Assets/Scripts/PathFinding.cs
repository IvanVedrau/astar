using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PathFinding : MonoBehaviour
{
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end coords
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    public bool UseHeuristic = true;
    public float StepDelay = 0.1f;

    [Header("Tile")]
    public GameObject Tile;

    [Header("Colors")]
    public Color EmptyColor = Color.white;
    public Color BlockedColor = new Color(0.2f, 0.2f, 0.2f);
    public Color StartColor = Color.green;
    public Color EndColor = Color.red;
    public Color SeenColor = new Color(0.6f, 0.9f, 1f);
    public Color VisitedColor = new Color(1f, 0.75f, 0.4f);
    public Color PathColor = Color.yellow;

    // Data for the "graph"
    private Node[,] MapGrid;

    // Tile grid for representation
    private TileView[,] Tiles;

    // "Queue" of seen nodes
    private List<Node> Seen = new List<Node>();

    private bool Running;

    private void SetCost(int i, int j, float c)
    {
        Node node = MapGrid[i, j];
        node.Cost = c;
        node.HCost = Heuristic(node);
        Tiles[i, j].SetCosts(node.Cost, node.HCost, node.FCost);
    }

    private float Heuristic(Node node)
    {
        return UseHeuristic ? Vector2Int.Distance(node.Coord, EndCoord) : 0f;
    }

    private int CompareNodes(Node a, Node b)
    {
        int byF = a.FCost.CompareTo(b.FCost);
        return byF != 0 ? byF : a.HCost.CompareTo(b.HCost);
    }

    private IEnumerator AStar()
    {
        Running = true;
        ResetSearch();

        int visitedCount = 0;
        SetCost(StartCoord.x, StartCoord.y, 0);
        Seen.Add(MapGrid[StartCoord.x, StartCoord.y]);

        while (Seen.Count > 0)
        {
            Seen.Sort(CompareNodes);
            Node current = Seen[0];
            Seen.RemoveAt(0);
            current.Visited = true;
            visitedCount++;

            if (current.Coord == EndCoord)
            {
                yield return ShowPath(current);
                string mode = UseHeuristic ? "A*" : "Dijkstra";
                Debug.Log($"{mode}: cost {current.Cost:F2}, visited {visitedCount}");
                Running = false;
                yield break;
            }

            foreach (Node next in GetNeighbours(current))
            {
                if (next.Visited) continue;

                float newCost = current.Cost + Vector2Int.Distance(current.Coord, next.Coord);
                if (newCost >= next.Cost) continue;

                SetCost(next.Coord.x, next.Coord.y, newCost);
                next.PrevCoord = current.Coord;
                if (!Seen.Contains(next)) Seen.Add(next);
            }

            UpdateTiles();
            yield return new WaitForSeconds(StepDelay);
        }

        Debug.Log("No path");
        Running = false;
    }

    private IEnumerator ShowPath(Node node)
    {
        while (true)
        {
            node.OnPath = true;
            UpdateTiles();
            yield return new WaitForSeconds(StepDelay);

            if (node.PrevCoord.x == -1) yield break;
            node = MapGrid[node.PrevCoord.x, node.PrevCoord.y];
        }
    }

    private List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();
        int x = node.Coord.x;
        int y = node.Coord.y;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                if (!IsFree(x + dx, y + dy)) continue;
                if (!IsFree(x + dx, y) || !IsFree(x, y + dy)) continue;
                neighbours.Add(MapGrid[x + dx, y + dy]);
            }
        }

        return neighbours;
    }

    private bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Width && y < Height;
    }

    private bool IsFree(int x, int y)
    {
        return IsInside(x, y) && !MapGrid[x, y].Blocked;
    }

    private void UpdateTiles()
    {
        foreach (Node node in MapGrid)
        {
            Tiles[node.Coord.x, node.Coord.y].Square.color = GetColor(node);
        }
    }

    private Color GetColor(Node node)
    {
        if (node.Coord == StartCoord) return StartColor;
        if (node.Coord == EndCoord) return EndColor;
        if (node.Blocked) return BlockedColor;
        if (node.OnPath) return PathColor;
        if (node.Visited) return VisitedColor;
        if (node.Cost < float.PositiveInfinity) return SeenColor;
        return EmptyColor;
    }

    private void ResetSearch()
    {
        Seen.Clear();

        foreach (Node node in MapGrid)
        {
            node.Cost = float.PositiveInfinity;
            node.HCost = 0;
            node.PrevCoord = new Vector2Int(-1, -1);
            node.Visited = false;
            node.OnPath = false;
            Tiles[node.Coord.x, node.Coord.y].Clear();
        }

        UpdateTiles();
    }

    private void Awake()
    {
        // This just creates the array, but DOES NOT initialize the node-objects
        MapGrid = new Node[Width, Height];
        // Go through the whole grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                MapGrid[i, j] = new Node(); // NEED TO INITIALIZE EACH ELEMENT!!!
                MapGrid[i, j].Coord.x = i;
                MapGrid[i, j].Coord.y = j;
            }
        }

        Tiles = new TileView[Width, Height];
    }

    void Start()
    {
        // Create the graphic representation of the grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                // Store the tile in Tiles-grid, set this transform as the parent
                GameObject tile = Instantiate(Tile,
                    new Vector3(MapGrid[i, j].Coord.x, MapGrid[i, j].Coord.y, 0),
                    Quaternion.identity, transform);
                Tiles[i, j] = tile.GetComponent<TileView>();
            }
        }

        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = Height / 2f + 0.5f;
        cam.transform.position = new Vector3((Width - 1) / 2f, (Height - 1) / 2f, -10f);

        ResetSearch();
    }

    void Update()
    {
        if (Running) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(AStar());
            return;
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            UseHeuristic = !UseHeuristic;
            Debug.Log(UseHeuristic ? "Mode: A*" : "Mode: Dijkstra");
            ResetSearch();
        }

        bool draw = Mouse.current.leftButton.isPressed;
        bool erase = Mouse.current.rightButton.isPressed;
        if (draw || erase) EditWall(draw);
    }

    private void EditWall(bool blocked)
    {
        Vector3 world = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        int x = Mathf.RoundToInt(world.x);
        int y = Mathf.RoundToInt(world.y);
        if (!IsInside(x, y)) return;

        Node node = MapGrid[x, y];
        if (node.Coord == StartCoord || node.Coord == EndCoord || node.Blocked == blocked) return;

        node.Blocked = blocked;
        ResetSearch();
    }
}