using UnityEngine;

public class LocalManagerPiece : MonoBehaviour
{
    public Vector2Int currentPos;
    public int Index;

    [SerializeField] private PieceData pieceData;
    public PieceMovement movementSystem { get; set; }
    public PieceManager PieceManagerReference { get; set; } = null;


    public void LocalStart(PieceManager manager)
    {
        PieceManagerReference = manager;

        movementSystem = GetComponent<PieceMovement>();
        movementSystem.LocalStart();
    }

    public void OnSelect()
    {
        HoverPossibleWay();
        movementSystem.StartCoroutine(movementSystem.UpMovement());
    }


    public void UnSelectGlobal()
    {
        movementSystem.StartCoroutine(movementSystem.DownMovement());
        UnSelectPath();
    }
    public void UnSelectPath()
    {
        foreach (Vector2Int pos in pieceData.Movements)
        {
            Vector2Int way = new Vector2Int(currentPos.x + pos.x, currentPos.y + pos.y);
            LocalManagerCell managerOfCell = BoardManager.instance.GetCell(way);
            managerOfCell.UnHover();
        }
    }

    public void SetNewIndex(Vector2Int newPos)
    {
       // print("Je suis : " + gameObject.name + " Et je dois aller a : " + new Vector2Int(newPos.x, newPos.y));

        //Set data of case
        BoardManager.instance.GetCell(newPos).IsSomeone = true;
        BoardManager.instance.GetCell(currentPos).IsSomeone = false;

        UnSelectPath();
        PieceManagerReference.ResetCurrentPiece();
        PieceManagerReference.previousPiecesSelected = null;

        currentPos = newPos;

        movementSystem.MoveTo(BoardManager.instance.GetCell(newPos).transform.position);
        PieceManagerReference.SendUpdateToNetwork(Index, newPos.x, newPos.y);
    }

  

    void HoverPossibleWay()
    {
        foreach(Vector2Int pos in pieceData.Movements)
        {
            Vector2Int way = new Vector2Int(currentPos.x + pos.x, currentPos.y + pos.y);
            LocalManagerCell managerOfCell = BoardManager.instance.GetCell(way);
            managerOfCell.Hover();
        }
        
    }
}
