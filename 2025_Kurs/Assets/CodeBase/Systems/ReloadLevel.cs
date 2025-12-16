using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadLevel : MonoBehaviour
{

    protected PlaySoundsComponent Sounds;

    private void Awake()
    {
        Sounds = GetComponent<PlaySoundsComponent>();
    }

    public void Reload()
    {
        var session = FindObjectOfType<GameSession>();
        DestroyImmediate(session);


        Sounds.Play("Die");
        var scene = SceneManager.GetActiveScene();
    }
}
