using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnComponent : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private GameObject _prefab;

    [ContextMenu("Spawn")]
    public void Spawn()
    {
        // Метод Instantiate позволяет клонировать и создавать объекты в разных пространствах
        // в качестве параметоров мы указываем, что за объект создаем,
        // далее координаты, где будет создаваться объект,
        // Quaternion - это поворот объекта при создании
        // identity - объект будет создане без изменений
        var instance = Instantiate(_prefab, _target.position, Quaternion.identity);
        instance.transform.localScale = _target.lossyScale;
    }

}
