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

    private void FillAt(Vector2Int pos)
    {
        if(!IsCoordinateInRange(pos)) 
        {
            Debug.LogError($"{pos} Out of range index is given");
            return; 
        }
        if (cells[pos.x, pos.y] == true)
        {
            Debug.LogError($"{pos} is already filled");
            return;
        }

        cells[pos.x,pos.y] = true;

    }

    private void ClearAt(Vector2Int pos)
    {
        if (!IsCoordinateInRange(pos)) 
        {
            Debug.LogError($"{pos} Out of range index is given");
            return; 
        }

        cells[pos.x, pos.y] = false;

    }

    public bool CanPlace(PieceShape shape, Vector2Int origin)
    {
        for (int i = 0; i < shape.CellCount; i++)
        {
            Vector2Int relativePos = shape.GetCell(i);
            Vector2Int boardPos = origin + relativePos;
            if(!IsCoordinateInRange(boardPos)) { return false; }
            if(IsFilled(boardPos)) { return false; }
        }

        return true;
    }

    public bool TryPlace(PieceShape shape, Vector2Int origin)
    {
        if(!CanPlace(shape, origin)) { return false; }

        for (int i = 0; i < shape.CellCount; i++)
        {
            Vector2Int relativePos = shape.GetCell(i);
            Vector2Int boardPos = origin + relativePos;

            FillAt(boardPos);
        }

        return true;
    }

}
