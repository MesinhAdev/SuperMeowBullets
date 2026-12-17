
using UnityEngine;
using System.Collections;

public class CorpsePiecePhysics : MonoBehaviour
{
    public void StartFalling(Rigidbody2D rb, float fallTime)
    {
        StartCoroutine(StopFalling(rb, fallTime));
    }

    private IEnumerator StopFalling(Rigidbody2D rb, float time)
    {
        yield return new WaitForSeconds(time);

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
