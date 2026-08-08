using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Для работы с TextMeshPro

public class PlayerWallet : MonoBehaviour
{
    public int coins = 0;
    public TMP_Text coinText; // Если используете обычный UI Text, измените на: public UnityEngine.UI.Text coinText;

    void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Если игрок коснулся объекта с тегом Coin
        if (other.CompareTag("Coin"))
        {
            coins++;            // Увеличиваем счетчик
            UpdateUI();         // Обновляем текст на экране
            Destroy(other.gameObject); // Удаляем монетку со сцены
        }
    }

    private void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + coins;
        }
    }
}