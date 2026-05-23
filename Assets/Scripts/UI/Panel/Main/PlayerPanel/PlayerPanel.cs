using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPanel : MonoBehaviour
{
    private Transform UIHealthSlider;
    private Transform UIDefenseSlider;

    private MainPanel uiParent;
    private HealthSystem healthSystem;

    private Player _player;
    private Player player => GetPlayer();


    private void Awake()
    {
        InitUI();
    }

    private void Update()
    {
        //Debug.Log(healthSystem.GetCanBeHit());

        if(player.GetPlayerDate().battleData.canBeUpdateDefense && healthSystem.Defense > 0f)
        {
            healthSystem.UpdateDefense();
            UIDefenseSlider.GetComponent<Slider>().value = healthSystem.Defense / healthSystem.MaxDefense;
        }
        if (healthSystem.Defense == 0f)
        {
            player.GetPlayerDate().battleData.canBeUpdateDefense = false;
        }
    }

    private Player GetPlayer()
    {
        if (_player != null) return _player;

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj != null)
        {
            _player = playerObj.GetComponent<Player>();
        }

        return _player;
    }

    public void InitUI()
    {
        UIHealthSlider = transform.Find("PlayerHealthSlider");
        UIDefenseSlider = transform.Find("PlayerDefenseSlider");

        UIHealthSlider.GetComponent<Slider>().value = 1f;
        UIDefenseSlider.GetComponent<Slider>().value = 0f;
    }

    public void RefreshUI(MainPanel uiParent, HealthSystem healthSystem)
    {
        this.uiParent = uiParent;
        this.healthSystem = healthSystem;

        UpdateHealth();
        UpdateDefense();
    }

    public void UpdateHealth()
    {
        UIHealthSlider.GetComponent<Slider>().value = healthSystem.Health / healthSystem.MaxHealth;
    }

    public void UpdateDefense()
    {
        UIDefenseSlider.GetComponent<Slider>().value = healthSystem.Defense / healthSystem.MaxDefense;
    }

    public void OnUpdateSlider()
    {
        UpdateHealth();
    }
}
