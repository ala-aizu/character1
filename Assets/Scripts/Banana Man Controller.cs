using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BananaManController : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("key: w");
            animator.SetTrigger("Walk");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("key: s");
            animator.SetTrigger("Stop");
        }
    }
}
