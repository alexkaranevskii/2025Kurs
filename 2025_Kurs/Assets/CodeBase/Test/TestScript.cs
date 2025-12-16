using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Ссылка на корутину
    private Coroutine _routine;

    private void Start()
    {
        _routine = StartCoroutine(SomeCoroutine()); 
    }

    [ContextMenu("Kill routine")]
    public void Kill()
    {
        StopCoroutine(_routine);
        Debug.Log($"Останавливаем корутину - {_routine}");
    }

    private IEnumerator SomeCoroutine()
    {
        Debug.Log("Стартуем корутину");

        while (enabled)
        {
            Debug.Log("Ждем две секунды");
            // прерывание корутины на одну секунду
            yield return new WaitForSeconds(1f);
            Debug.Log("Две секунды прошло");
            // вызываем другу корутину
            Debug.Log("Вызываем другу корутину");
            yield return AnotherCoroutine();
           
        }     
    }
    private IEnumerator AnotherCoroutine()
    {
        Debug.Log("Стартуем другую корутину");
        Debug.Log("Ждем две секунды в другой корутине");
        // прерывание корутины на одну секунду
        yield return new WaitForSeconds(1f);
        Debug.Log("Две секунды прошло в другой корутине");  
    }
}
