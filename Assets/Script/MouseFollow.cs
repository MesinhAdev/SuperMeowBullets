using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    void Start()
    {
        // Oculta o cursor do mouse
        Cursor.visible = false;
    }

    void Update()
    {
        // Converte a posição do mouse para o mundo da Unity
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Mantém o objeto na posição do mouse, mas mantendo a profundidade (Z) original
        transform.position = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
    }
}
