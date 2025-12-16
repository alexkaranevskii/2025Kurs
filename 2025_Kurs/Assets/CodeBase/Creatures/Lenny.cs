using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class Lenny : Creature
{
    [SerializeField] private float _interactionRadius;
    [SerializeField] private CheckCircleOverlap _interactionCheck;

    [Space]
    [Header("Particles")]
    [SerializeField] private ParticleSystem _hitParticles;

    [SerializeField] private SpawnComponent _footStepParticles;

    [Header("Controllers")]
    [SerializeField] private AnimatorController _lenny;

    private SpriteRenderer _sprite;

    private GameSession _session;

    protected override void Awake()
    {
        base.Awake();
        _sprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
      //  Animator.runtimeAnimatorController = _lenny;
        _session = FindObjectOfType<GameSession>();
        var health = GetComponent<HealthComponent>();
        health.SetHealth(_session.Data.Hp);
      //  UpdateHeroWeapon();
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
    
    }

    internal void Interact()
    {
        // _interactionCheck.Check();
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
        
       // if (!_session.Data.IsArmed) return;
        base.Attack();
    }


    /*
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
        */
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
        Handles.color = IsGrounded() ? HandlesUtils.TransparentGreen : HandlesUtils.TransparentRed;
        Handles.DrawSolidDisc(transform.position + GroundCheckPositionDelta, Vector3.forward, GroundCheckRadius);
    }
#endif


}
