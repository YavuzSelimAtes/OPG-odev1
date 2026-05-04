using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Controller : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float damage = 20f;
    Rigidbody2D rb;
    Animator anim;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.left * moveSpeed;

        anim = GetComponent<Animator>();

        Destroy(gameObject, 25f);
    }   

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if(GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;
            rb.velocity = Vector2.zero;
            Health targetHealth = collision.gameObject.GetComponent<Health>();
            
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }
            anim.SetTrigger("isDead");
        }
    }

    void Dead()
    {
        Destroy(gameObject);
    }
}
