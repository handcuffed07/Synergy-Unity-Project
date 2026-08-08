using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public float explosionForce = 300f; // Сила отталкивания

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null)
            {
                // Наносим урон, равный максимальному HP (сразу 0 HP и гибель)
                health.TakeDamage(health.maxHealth);
            }

            // Уничтожаем бочку
            Destroy(gameObject);
        }
    }
}