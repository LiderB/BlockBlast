using UnityEngine;

public class Board
{
    public const int WIDTH = 8, HEIGHT = 8;

    private bool[,] cells = new bool[WIDTH, HEIGHT];

    public bool IsFilled(Vector2Int coordinate) {
        if (IsCoordinateInRange(coordinate))
        {
            return cells[coordinate.x, coordinate.y];
        }
        return false;
    }

    public bool IsCoordinateInRange(Vector2Int pos) => ((pos.x >= 0 && pos.x < WIDTH) && (pos.y >= 0 && pos.y < HEIGHT));

    public void FillAt(Vector2Int pos)
    {
        if(!IsCoordinateInRange(pos)) 
        {
            Debug.LogError("Out of range index is given");
            return; 
        }
        if (cells[pos.x, pos.y] == true)
        {
            Debug.LogError($"{pos} is already filled");
            return;
        }

        cells[pos.x,pos.y] = true;

    }

    public void ClearAt(Vector2Int pos)
    {
        if (!IsCoordinateInRange(pos)) 
        {
            Debug.LogError("Out of range index is given");
            return; 
        }

        cells[pos.x, pos.y] = false;

    }

}
