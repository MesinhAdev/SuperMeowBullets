using UnityEngine;

public class Npc : MonoBehaviour
{
    [SerializeField] DialogController dia;
    [TextArea(5, 8)]
    [SerializeField] string[] pages;

    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            dia?.OpenDialog(pages);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
