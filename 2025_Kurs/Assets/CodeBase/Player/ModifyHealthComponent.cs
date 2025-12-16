using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModifyHealthComponent : MonoBehaviour
{
    // Значение урона
    [SerializeField] private int _hpDelta;

   public void Apply(GameObject target)
   {
        // в переменную healthComponent получим комопнент HealthComponent
        var healthComponent = target.GetComponent<HealthComponent>();

        // если healthComponent не равен нулю
        if (healthComponent != null)
        {
            // Используем ApplyDamage, с параметром _damage
            healthComponent.ModifyHealth(_hpDelta);
        } 
   }
}
