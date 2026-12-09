using UnityEngine;
using System.Collections.Generic;
public class InputPlayer : MonoBehaviour
{
    [SerializeField] private PieceManager pieceManager;
 
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if (GameManager.instance != null)
            {
                print("je suis le player " + GameManager.instance.LocalPlayerIndex);
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                LocalManagerPiece dataPiece = hitInfo.collider.GetComponent<LocalManagerPiece>();
                LocalManagerCell dataCell = hitInfo.collider.GetComponentInParent<LocalManagerCell>();



                if (dataCell != null)
                {
                    if(pieceManager.currentPieceSelected != null)
                    {
                        pieceManager.currentPieceSelected.SetNewIndex(dataCell.PosOfCell);
                    }
                }

                if (dataPiece != null)
                {

                    dataPiece.OnSelect();

                    pieceManager.ResetPieceSelected();
                    pieceManager.UnSelect(dataPiece);
                    pieceManager.currentPieceSelected = dataPiece;
                }
            }
        }
    }
    
}
