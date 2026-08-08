using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Если используете TextMeshPro

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    
    public TMP_Text hpText; // Ссылка на текст HP (если обычный UI, измените на Text)

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // Метод нанесения урона
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Ограничиваем, чтобы здоровье не уходило ниже 0
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        // Проверяем гибель
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (hpText != null)
        {
            hpText.text = "HP: " + currentHealth;
        }
    }

    void Die()
    {
        Debug.Log("Игрок погиб!");
        // Уничтожаем объект игрока
        Destroy(gameObject);
    }
}