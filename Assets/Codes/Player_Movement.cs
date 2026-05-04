using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] private GameObject restartButton;
    Vector2 speed = Vector2.zero;
    Rigidbody2D rb;
    Animator playerAnim;
    float acceleration = 0.01f;
    float deceleration = 0.002f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if(Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            playerAnim.SetBool("Down", true);
            if(speed.y > -0.9f)
                speed += Vector2.down * acceleration;
        }
        else
        {
            playerAnim.SetBool("Down", false);
        }
        if(Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            playerAnim.SetBool("Up", true);
            if(speed.y < 0.9f)
                speed += Vector2.up * acceleration;
        }
        else
        {
            playerAnim.SetBool("Up", false);
        }
        
        if(!Input.anyKey && !Input.anyKeyDown)
        {
            if(speed.y > 0)
            {
                speed.y -=  deceleration;
                if(speed.y < 0)
                    speed.y = 0;
            }
            else if(speed.y < 0)
            {
                speed.y +=  deceleration;
                if(speed.y > 0)
                    speed.y = 0;
            }
        }

        rb.velocity = speed;
    }

    void Dead()
    {
        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
        
        Time.timeScale = 0f;
        Destroy(gameObject); 
    }

}
