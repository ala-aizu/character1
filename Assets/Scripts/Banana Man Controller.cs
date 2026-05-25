using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BananaManController : MonoBehaviour
{
    Animator animator;

    public InputActionReference xrMoveAction;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            Debug.Log("key: 1");
            animator.SetTrigger("Walk");
        }
        if (Input.GetKeyDown(KeyCode.Alpha0)) {
            Debug.Log("key: 0");
            animator.SetTrigger("Stop");
        }

        if (xrMoveAction.action.IsPressed())
        {
            animator.SetTrigger("Walk");
        }
        else
        {
            animator.SetTrigger("Stop");
        }
    }
}
