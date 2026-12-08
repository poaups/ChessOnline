using UnityEngine;
using System.Collections.Generic;
public class PieceManager : MonoBehaviour
{
    [SerializeField] private List<LocalManagerPiece> pieceList;
    [SerializeField] private BoardManager boardManager;
    public LocalManagerPiece currentPieceSelected { get; set; }
    public LocalManagerPiece previousPiecesSelected;


    public void LocalStart()
    {
        for (int i = 0; i < pieceList.Count; i++)
        {
            LocalManagerPiece piece = pieceList[i];

            piece.LocalStart(this);
            piece.Index = i;

            boardManager.GetCell(piece.currentPos).IsSomeone = true;
        }
    }
    
    public void ResetCurrentPiece()
    {
        currentPieceSelected = null;
    }

    public void ResetPieceSelected()
    {
        if (previousPiecesSelected != null)
        {
            previousPiecesSelected.UnSelectGlobal();
        }
    }
    public void UnSelect(LocalManagerPiece newSelected)
    {
        previousPiecesSelected = newSelected;
    }
    public void SendUpdateToNetwork(int index,int x, int y)
    {
        print("Je dois update : " + pieceList[index] + " a : " + x + " : " + y);
        GameManager.instance.UpdatePosition(index, x,y);
    }

    public void UpdatePositionFromNetwork(int index,int x, int y)
    {
        pieceList[index].movementSystem.AnimationNetwork(boardManager.GetCell(new Vector2Int(x, y)).transform.position);
       // pieceList[index].transform.position = boardManager.GetCell(new Vector2Int(x, y)).transform.position;
        print("Je dois modifier : " + pieceList[index] + " a : " + x + " : " + y);
    }



}
