using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class Hero : Creature
{
    [SerializeField] private float _interactionRadius;
    [SerializeField] private CheckCircleOverlap _interactionCheck;
    [SerializeField] private int _damageForEnemy;

    [Space][Header("Particles")]
    [SerializeField] private ParticleSystem _hitParticles;

    [SerializeField] private SpawnComponent _footStepParticles;

    [Header("Controllers")]
    [SerializeField] private AnimatorController _armed;
    [SerializeField] private AnimatorController _disaremed;

    protected PlaySoundsComponent Sounds;
    private SpriteRenderer _sprite;

    private GameSession _session;

    protected override void Awake()
    {
        base.Awake();
        _sprite = GetComponent<SpriteRenderer>();
        Sounds = GetComponent<PlaySoundsComponent>();
    }

    private void Start()
    {
        _session = FindObjectOfType<GameSession>();
        var health = GetComponent<HealthComponent>();
        health.SetHealth(_session.Data.Hp);
        UpdateHeroWeapon();
    }

    public void OnHealthChanged(int currentHealth)
    {
        _session.Data.Hp = currentHealth;
    }

    protected override void Update()
    {
        base.Update();

        if (Direction.magnitude > 0)
        {
            var delta = Direction * _speed * Time.deltaTime;
            transform.position = transform.position + new Vector3(delta.x, delta.y, transform.position.z);
        }
    }
    
    public override void TakeDamage()
    {
        base.TakeDamage();

        if (_session.Data.Coins > 0)
        {
            SpawnCoins();
        }
    }

    internal void Interact()
    {
        //_interactionCheck.Check();
        var size = Physics2D.OverlapCircleNonAlloc(transform.position, _interactionRadius,
            _interactionResult, _interactionLayer);

        for (int i = 0; i < size; i++)
        {
            var interactable = _interactionResult[i].GetComponent<InteractableComponent>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }

    }

    public override void Attack()
    {
        if (!_session.Data.IsArmed) return;
        base.Attack();
    }


    public void ArmHero()
    {
        Debug.Log("Сработал метод ArmHero в Hero");
        _session.Data.IsArmed = true;
        Animator.runtimeAnimatorController = _armed;
    }

    private void UpdateHeroWeapon()
    {
        if (_session.Data.IsArmed)
        {
            Animator.runtimeAnimatorController = _armed;
        }
        else
        {
            Animator.runtimeAnimatorController = _disaremed;
        }
    }

    /*
    public void SpawnFootDust()
    {
       _footStepParticles.Spawn();
    }

     var size = Physics2D.OverlapCircleNonAlloc(transform.position, _interactionRadius,
            _interactionResult, _interactionLayer);

        for (int i = 0; i < size; i++)
        {
            var interactable = _interactionResult[i].GetComponent<InteractableComponent>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }


    */

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Handles.color = IsGrounded() ? HandlesUtils.TransparentGreen :  HandlesUtils.TransparentRed;
        Handles.DrawSolidDisc(transform.position + GroundCheckPositionDelta, Vector3.forward, GroundCheckRadius);
    }
#endif

    public void SaySomething(string message)
    {
        Debug.Log(message);
    }


    public void AddCoins(int coins)
    {
        _session.Data.Coins += coins;
        Debug.Log($"{coins} монет добавлены");
    }

    private void SpawnCoins()
    {
        var numCoinsToDispose = Math.Min(_session.Data.Coins, 5);
        _session.Data.Coins -= numCoinsToDispose;

        var burst = _hitParticles.emission.GetBurst(0);
        burst.count = numCoinsToDispose;
        _hitParticles.emission.SetBurst(0, burst);

        // Включить GameObject с частицами
        _hitParticles.gameObject.SetActive(true);
        // Проиграть клип с частицами
        _hitParticles.Play();   
    }

}


