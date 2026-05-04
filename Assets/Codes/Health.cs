using UnityEngine.Events;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float scoreValue = 10f; 
    private float currentHealth;
    [SerializeField] UnityEvent<float> OnHealthChanged;
    private Animator anim;
    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        OnHealthChanged?.Invoke(currentHealth / maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if(GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;

        if (anim != null) 
        {
            anim.SetTrigger("isDead");  
        }

        ScoreBar.Instance.addScore(scoreValue);
    }
}
