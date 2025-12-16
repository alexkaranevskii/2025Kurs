using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private int _health;
    [SerializeField] private UnityEvent _onDamage;
    [SerializeField] private UnityEvent _onDie;
    [SerializeField] private UnityEvent _onHealth;
    [SerializeField] private HealhtChangeEnent _onChange;

    public void ModifyHealth(int healthDelta)
    {
        _health += healthDelta;
        _onChange?.Invoke(_health);

        if (healthDelta < 0)
        {
            _onDamage?.Invoke();
        }

        if (healthDelta > 0)
        {
            _onHealth?.Invoke();
        }

        if (_health <= 0)
        {
            _onDie?.Invoke();
        }
    }

/*
#if UNITY_EDITOR
    [ContextMenu ("Update Health")]
    private void Update()
    {
        _onChange?.Invoke(_health);
    }
#endif
*/

    public void SetHealth(int health)
    {
        _health = health;
    }


    [Serializable]
    public class HealhtChangeEnent : UnityEvent<int>
    {

    }



    public int GetHealth(int _health)
    {
        int health = _health;
        Debug.Log("health: " + health);
        return health;
       
    }


}
