using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
public class PieceMovement : MonoBehaviour
{
    [SerializeField] private float offset;
    [SerializeField] private float power;

    private PieceManager pieceManager;

    public void LocalStart()
    {
        pieceManager = GetComponent<LocalManagerPiece>().PieceManagerReference;
    }

    public void MoveTo(Vector3 newPosition)
    {
       // print(transform.position);
      //  print(newPosition);

      //  StartCoroutine(MoveToAnimation(newPosition));
        //transform.position = newPosition;

    }
    public IEnumerator UpMovement()
    {
        Vector3 finalPos = new Vector3(transform.position.x, transform.position.y + offset, transform.position.z);
        while (transform.position.y <= finalPos.y)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * power);
            yield return null;
        }
    }


    public void AnimationNetwork(Vector3 newPosition)
    {
        StartCoroutine(MoveToAnimation(newPosition));
    }


    IEnumerator MoveToAnimation(Vector3 finalPos)
    {
        //print("Coroutine");
        //print(Vector3.Distance(transform.position, finalPos) <= 0.1f);

        //while (Vector3.Distance(transform.position ,finalPos) <= 0.1f)
        //{
        //    print("while");
        //    transform.Translate(Vector3.forward * Time.deltaTime * power);
        //    yield return null;
        //}

        Vector3 startPos = transform.position;
        float elapsed = 0;

        while (elapsed < 2)
        {
            transform.position = Vector3.Lerp(startPos, finalPos, elapsed / 2);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = finalPos; // Ensure final position is exact
    }

   
    public IEnumerator DownMovement()
    {
        Vector3 finalPos = new Vector3(transform.position.x, transform.position.y - offset, transform.position.z);
        while (transform.position.y >= finalPos.y)
        {
            transform.Translate(-Vector3.forward * Time.deltaTime * (power*2));

            yield return null;
        }
    }
}
