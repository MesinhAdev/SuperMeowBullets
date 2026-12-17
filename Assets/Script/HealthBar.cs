using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider; // Referência ao Slider da barra de vida
    public Gradient gradient; // Gradiente para mudar de cor conforme a vida diminui
    public Image fill; // Parte colorida da barra de vida
    public float smoothSpeed = 5f; // Velocidade do efeito smooth
    private Animator animator;

    private float targetHealth; // Armazena o valor desejado da vida

    private void Start()
    {
        targetHealth = slider.maxValue; // Inicializa com a vida cheia
        animator = GetComponent<Animator>();
    }

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;
        targetHealth = health;
        fill.color = gradient.Evaluate(1f); // Começa com a cor máxima do gradiente
    }

    public void SetHealth(int health)
    {
        targetHealth = health; // Define o novo valor da barra
    }

    private void Update()
    {
        // Faz a interpolação suave entre o valor atual e o valor desejado
        slider.value = Mathf.Lerp(slider.value, targetHealth, Time.deltaTime * smoothSpeed);
        fill.color = gradient.Evaluate(slider.normalizedValue); // Atualiza a cor
    }
}
