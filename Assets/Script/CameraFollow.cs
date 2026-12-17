using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Referência ao player
    private Transform cameraHolder; // Objeto que será o pai da câmera
    public Vector3 offset = new Vector3(0, 5, -10); // Ajuste da posição da câmera
    public float smoothSpeed = 5f; // Velocidade de suavização

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player não atribuído à câmera!");
            return;
        }

        // Criar um objeto vazio para ser o "pai" da câmera
        GameObject holder = new GameObject("CameraHolder");
        cameraHolder = holder.transform;

        // Ajustar a posição inicial do holder
        cameraHolder.position = player.position + offset;

        // Tornar a câmera filha do holder
        transform.SetParent(cameraHolder);
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            // Move o holder para seguir o player suavemente
            Vector3 targetPosition = player.position + offset;
            cameraHolder.position = Vector3.Lerp(cameraHolder.position, targetPosition, smoothSpeed * Time.fixedDeltaTime);
        }
    }

    void LateUpdate()
    {
        // Garante que a câmera está na posição correta do holder
        transform.position = cameraHolder.position;
    }
}
