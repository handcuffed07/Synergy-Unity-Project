using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 2f;     // Скорость движения
    public float distance = 4f;  // Амплитуда (на сколько метров сдвигается)

    private Vector3 startPosition;

    void Start()
    {
        // Запоминаем стартовую позицию
        startPosition = transform.position;
    }

    void Update()
    {
        // Вычисляем смещение по оси X на основе синусоиды
        float newX = startPosition.x + Mathf.Sin(Time.time * speed) * distance;

        // Обновляем позицию
        transform.position = new Vector3(newX, startPosition.y, startPosition.z);
    }
}