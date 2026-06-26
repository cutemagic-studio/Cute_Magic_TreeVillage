using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class MultiCharacterAnimationController : MonoBehaviour
{
    [SerializeField] private Animator[] animators;

    [SerializeField]
    private string[] parameters =
    {
        "Idle",
        "Attack",
        "Walk",
        "Run",
        "Jump_1",
        "Jump_2",
        "NodFirmly",
        "NodSlightly",
        "ShakeHead",
        "ShakeHead_2"
    };

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            print("Idle");
            SetAnimationIndex(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            print("Attack");
            SetAnimationIndex(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            print("Walk");
            SetAnimationIndex(2);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            print("Run");
            SetAnimationIndex(3);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            print("Jump_1");
            SetAnimationIndex(4);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            print("Jump_2");
            SetAnimationIndex(5);
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            print("NodFirmly");
            SetAnimationIndex(6);
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            print("NodSlightly");
            SetAnimationIndex(7);
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            print("ShakeHead");
            SetAnimationIndex(8);
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            print("ShakeHead_2");
            SetAnimationIndex(9);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            SetAnimationIndex(10);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            SetAnimationIndex(11);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            SetAnimationIndex(12);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SetAnimationIndex(13);
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            SetAnimationIndex(14);
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            SetAnimationIndex(15);
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            SetAnimationIndex(16);
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            SetAnimationIndex(17);
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            SetAnimationIndex(18);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            SetAnimationIndex(19);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            SetAnimationIndex(20);
        }
    }

    private void SetAnimation(string activeParameter)
    {
        foreach (var animator in animators)
        {
            if (animator == null)
                continue;

            foreach (var p in parameters)
                animator.SetBool(p, p == activeParameter);
        }
    }

    private void SetAnimationIndex(int animationIndex)
    {
        foreach (var animator in animators)
        {
            if (animator == null)
                continue;

            foreach (var p in parameters)
                animator.SetFloat("PetAnimIndex", animationIndex);
        }
    }
}
