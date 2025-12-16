using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{

    // Самый первый метод. Вызывается при загрузке GameObject
    private void Awake()
    {
        Debug.Log(" Вызываем Awake()");
    }
    private void OnEnable()
    {
        Debug.Log(" Вызываем OnEnable()");
    }

    void Start()
    {
        Debug.Log(" Вызываем Start()");
      //  Debug.Log(name + " Имя объекта");
     //   Debug.Log(transform.position.x + " позиция объекта по x");
    }

    void FixedUpdate()
    {
        Debug.Log(" Вызываем FixedUpdate()");
    }


    void Update()
    {
        Debug.Log(" Вызываем Update()");
    }

    void LateUpdate()
    {
        Debug.Log(" Вызываем LateUpdate()");
    }

    void OnDisable()
    {
        Debug.Log(" Вызываем OnDisable()");
    }

    void OnDestroy()
    {
        Debug.Log(" Вызываем OnDestroy()");
    }

}
