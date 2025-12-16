using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    [SerializeField] private GameObject _objectDestroy;

    public void UniversalDestroyObject()
    {
        Destroy(_objectDestroy);
    }
}
