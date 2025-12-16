using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] private PlayerData _date;
    public PlayerData Data => _date;

    private void Awake()
    {
        if (IsSessionExit())
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            DontDestroyOnLoad(this);
        }
    }
    private bool IsSessionExit()
    {
        var sessions = FindObjectsOfType<GameSession>();
        foreach (var gamesession in sessions)
        {
            {
                if(gamesession != this)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
