using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExitComponent : MonoBehaviour
{
    [SerializeField] private string _sceneName;
    public void Exit()
    {
        Debug.Log("Переходим на следующий уровень");
        SceneManager.LoadScene(_sceneName);
    }

}
