using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 20f;
    [SerializeField] float damage = 10f;
    [SerializeField] float lifeTime = 5f;
    [SerializeField] AudioClip[] bulletSounds;  
    [SerializeField] Vector2 direction = Vector2.right; 

    Rigidbody2D rb;
    Animator anim;
    AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = direction * speed;

        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        audioSource.PlayOneShot(bulletSounds[Random.Range(0, bulletSounds.Length)]);

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            Debug.Log("Enemy hit!");
            rb.velocity = Vector2.zero;
            Health targetHealth = collision.GetComponent<Health>();
            
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }
            anim.SetTrigger("isHit");
        }
        else if (collision.tag == "NoBullet")
        {
            rb.velocity = Vector2.zero;
            Destroy(gameObject);
        }
        else if (collision.tag == "Player")
        {
            rb.velocity = Vector2.zero;
            Health targetHealth = collision.GetComponent<Health>();
            
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }

    public void isHit()
    {
        Destroy(gameObject);
    }
}