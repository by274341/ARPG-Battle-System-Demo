using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BossPanel : MonoBehaviour
{
    private Transform UIHealthSlider;

    private Transform target;

    private HealthSystem healthSystem;

    private void Awake()
    {
        InitUI();
    }

    private void InitUI()
    {
        UIHealthSlider = transform.Find("EnemyHealthSlider");
       
        UIHealthSlider.GetComponent<Slider>().value = 1f;
        UIHealthSlider.gameObject.SetActive(false);
    }

    public void RefreshUI(Transform target)
    {
        if (target == null)
        {
            gameObject.SetActive(false);

            return;
        }
        UIHealthSlider.gameObject.SetActive(true);
        healthSystem = target.GetComponent<HealthSystem>();

        if (healthSystem == null) return;
        
        UIHealthSlider.GetComponent<Slider>().value = healthSystem.Health / healthSystem.MaxHealth;
    }
}
