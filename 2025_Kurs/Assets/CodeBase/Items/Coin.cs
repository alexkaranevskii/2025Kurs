using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public static Action<int> OnCoinCollected;

    public int value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Это монетка");
            OnCoinCollected?.Invoke(value);
            Destroy(gameObject);
        }
    }
}
