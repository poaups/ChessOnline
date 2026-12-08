using UnityEngine;

public class StartSetup : MonoBehaviour
{
    [SerializeField] private PieceManager pieceManager;
    [SerializeField] private BoardManager boardManager;
    void Start()
    {
        boardManager.LocalStart();
        pieceManager.LocalStart();
    }

}
