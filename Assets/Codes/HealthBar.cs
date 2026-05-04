using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] Slider healthSlider;
    [SerializeField] Canvas canvasComponent;
    [SerializeField] float showDuration = 0.5f;

    private float timer;

    void Start()
    {
        if (canvasComponent != null)
        {
            canvasComponent.enabled = false;
        }
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            
            if (timer <= 0 && canvasComponent != null)
            {
                canvasComponent.enabled = false;
            }
        }
    }

    public void UpdateHealthBar(float fillAmount)
    {
        Debug.Log("Updating health bar with fill amount: " + fillAmount);
        if (healthSlider != null)
            healthSlider.value = fillAmount;

        if (canvasComponent != null)
        {
            canvasComponent.enabled = true;
            timer = showDuration; 
        }

        if(fillAmount <= 0)
        {
            if (canvasComponent != null)
            {
                canvasComponent.gameObject.SetActive(false);
            }
        }
    }
}