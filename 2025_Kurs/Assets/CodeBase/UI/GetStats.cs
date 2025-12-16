using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GetStats : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI healthText;

    [SerializeField] private HealthComponent _healthComponent;
    private int _health;

    void Start()
    {
        _healthComponent = GetComponent<HealthComponent>();
        _health = GetComponent<HealthComponent>().GetHealth(_health);

    }


    void Update()
    {
        UpdateStats();
    }

    private void UpdateStats()
    {
        healthText.text = "hp " + _health.ToString();
    }
   
}
