using UnityEngine;

[CreateAssetMenu(fileName = "NewShape", menuName = "Block Blast/Piece Shape")]
public class PieceShape : ScriptableObject
{
    [SerializeField] private Vector2Int[] cells;

    public int CellCount => cells.Length;

    public Vector2Int GetCell(int index) => cells[index];
}