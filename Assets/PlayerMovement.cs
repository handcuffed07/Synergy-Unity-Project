using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public ParticleSystem dustParticles; // Поле для привязки системы частиц

    private Rigidbody rb;
    private Vector3 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Считываем нажатия клавиш WASD или стрелок
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        movement = new Vector3(moveX, 0f, moveZ).normalized;

        // Управление частицами: включаем при движении, выключаем при остановке
        if (dustParticles != null)
        {
            var emission = dustParticles.emission;
            // Если вектор движения не равен нулю — значит, игрок идет
            emission.enabled = movement.sqrMagnitude > 0;
        }
    }

    void FixedUpdate()
    {
        // Перемещаем физическое тело
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}