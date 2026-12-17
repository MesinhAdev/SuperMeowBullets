using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairShake : MonoBehaviour
{
    [SerializeField] private float amplitude = 10f; // Ângulo máximo de rotação (graus)
    [SerializeField] private float velocidade = 2f; // Velocidade do balanço

    private float tempoInicial;

    void Start()
    {
        tempoInicial = Random.Range(0f, Mathf.PI * 2); // Faz com que cada telefone comece em um ponto diferente do balanço
    }

    void Update()
    {
        float angulo = Mathf.Sin(Time.time * velocidade + tempoInicial) * amplitude;
        transform.rotation = Quaternion.Euler(0, 0, angulo);
    }
}
