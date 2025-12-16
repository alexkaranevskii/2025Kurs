using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.ParticleSystem;

public class MobAI : MonoBehaviour
{
    [SerializeField] private LayerCheck _vision;
    [SerializeField] private LayerCheck _canAttack;

    [SerializeField] private float _alarmDealy = 0.5f; 

    private Coroutine _current;
    private GameObject _target;

    private SpawnListComponent _particles;

    private Creature _creature;


    private void Awake()
    {
        _particles = GetComponent<SpawnListComponent>();
        _creature = GetComponent<Creature>();
    }

    private void Start()
    {
        StartState(Patrolling());
    }

    public void OnHeroInVision(GameObject go)
    {
        Debug.Log("Вижу еду");
        _target = go;
        StartState(AgroToHero());
    }

    private IEnumerator AgroToHero()
    {
      //  _particles.Spawn("Exclamation");
        Debug.Log("Увидел добычу, собюираюсь бежать к нему!");
        yield return new WaitForSeconds(_alarmDealy);
        StartState(GoToHero());
    }


    private IEnumerator GoToHero()
    {
        while (_vision.IsTouchingLayer)
        {
            Debug.Log("Иду к герою, буду Кусь!");
            SetDirectionToTarget();
        }
        yield return null;
    }

    private void SetDirectionToTarget()
    {
        // получаем вектор направления из одной точки в другую
        var direction = _target.transform.position - transform.position;
        direction.y = 0;
        _creature.SetDirection(direction);
    }

    private IEnumerator Patrolling()
    {
        yield return null;
    }

    private void StartState(IEnumerator coroutine)
    {
        if(_current != null)
        {
            StopCoroutine(_current);
            _current = StartCoroutine(coroutine);
        }
    }
}
