using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusTrigger : MonoBehaviour 
{
    private Animator animator;

    void Start() 
    {
        // Получаем ссылку на Animator, висящий на этом же кубе
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other) 
    {
        // Когда объект с тегом Player входит в зону — включаем анимацию
        if (other.CompareTag("Player")) 
        {
            animator.SetBool("isPlayerNear", true);
        }
    }

    void OnTriggerExit(Collider other) 
    {
        // Когда игрок выходит из зоны — возвращаем в исходное состояние
        if (other.CompareTag("Player")) 
        {
            animator.SetBool("isPlayerNear", false);
        }
    }
}
