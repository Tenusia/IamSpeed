using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float turningSpeed = 10f;
    [SerializeField] float turnRotation = 30f;
    [SerializeField] ParticleSystem explosionParticle;

    Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        Movement();
    }

    private void Movement()
    {
        

        // Smooth rotating with transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turningRate * Time.deltaTime); OR Slerp
        if (Input.GetKey(KeyCode.A))
        {
            transform.localPosition = new Vector3(transform.localPosition.x - turningSpeed * Time.deltaTime, 1, 0);
            transform.localRotation = Quaternion.Euler(0, -turnRotation, 0);
        }

        else if (Input.GetKey(KeyCode.D))
        {
            transform.localPosition = new Vector3(transform.localPosition.x + turningSpeed * Time.deltaTime, 1, 0);
            transform.localRotation = Quaternion.Euler(0, turnRotation, 0);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    
    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Enemy")
        {
            animator.SetTrigger("CrashFront");
            Crash();
        }
        else if (other.tag == "CurbL")
        {
            animator.SetTrigger("CrashSideL");
            Crash();
        }
        else if (other.tag == "CurbR")
        {
            animator.SetTrigger("CrashSideR");
            Crash();
        }
    }

    private void Crash()
    {
        explosionParticle.Play();

        // TURN OFF CONTROLS -> MAKE EVENT THAT IS PICKED UP BY GAME MANAGER
        // REDUCE STOP FLOOR SPEED
        // ADD TIMER / TRIGGER, to Show UI
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); -> Better to add in UI for restart, upgrade or quit.
    }
}
