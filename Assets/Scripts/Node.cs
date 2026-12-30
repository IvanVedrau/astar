using UnityEngine;

public class Node
{
    public Vector2Int Coord;
    public float Cost; //g
    public float HCost;
    public float FCost => Cost + HCost;
    public Vector2Int PrevCoord;
    public bool Blocked;
    public bool Visited;
    public bool OnPath;

    // Constructor
    public Node()
    {
        Coord = new Vector2Int(-1, -1);
        Cost = -1;
        PrevCoord = new Vector2Int(-1, -1);
        Blocked = false;
    }
}