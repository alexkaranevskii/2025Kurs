using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmHeroComponent : MonoBehaviour
{
    public void ArmHero(GameObject go)
    {
        var Hero = go.GetComponent<Hero>();
        if (Hero != null) 
        {
            Hero.ArmHero();
            Debug.Log("Сработал метод ArmHero в ArmHeroComponent");
        }
    }
}
