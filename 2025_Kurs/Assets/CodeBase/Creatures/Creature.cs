using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Creature : MonoBehaviour
{
    [Space]
    [Header("Params")]
    [SerializeField] protected float _speed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private int _damageVelocity;
    [SerializeField] private int _damageForEnemy;

    [SerializeField] private float _damageJumpSpeed;

    [Header("Checker")]
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerCheck _groundCheck;
    [SerializeField] private CheckCircleOverlap _attackRange;
    [SerializeField] protected float GroundCheckRadius;
    [SerializeField] protected Vector3 GroundCheckPositionDelta;

    [Header("Spawn")]
    [SerializeField] private SpawnListComponent _particles;

    protected Collider2D[] _interactionResult = new Collider2D[1];
    [SerializeField] protected LayerMask _interactionLayer;


    protected Rigidbody2D Rigidbody;
    protected Vector2 Direction;
    protected Animator Animator;

    private bool _isGrounded;

    private static readonly int IsGroundKey = Animator.StringToHash("isGround");
    private static readonly int IsRunningKey = Animator.StringToHash("isRunning");
    private static readonly int VerticalVelocity = Animator.StringToHash("verticalVelocity");
    private static readonly int Hit = Animator.StringToHash("hit");
    private static readonly int AttackKey = Animator.StringToHash("attack");


    protected virtual void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }

    public void SetDirection(Vector2 direction)
    {
        Direction = direction;
    }

    protected virtual void Update()
    {
       _isGrounded = IsGrounded();
    }

    protected bool IsGrounded()
    {
        var hit = Physics2D.CircleCast(transform.position + GroundCheckPositionDelta, GroundCheckRadius,
            Vector2.down, 0, _groundLayer);

        return hit.collider != null;
    }

    private void FixedUpdate()
    {
        Rigidbody.velocity = new Vector2(Direction.x * _speed, Rigidbody.velocity.y);
        var isJumping = Direction.y > 0;

        // если нажата клавиша прыжок
        if (isJumping)
        {
            // если герой на земле
            if (_isGrounded && Rigidbody.velocity.y <= 0)
            {
                // то прыгаем
                Rigidbody.AddForce(Vector2.up * _jumpSpeed, ForceMode2D.Impulse);
                //  Sounds.Play("Jump");
            }
        }
        // если клавиша прыжок не нажата и скорость движения больше нуля
        else if (Rigidbody.velocity.y > 0)
        {
            // скорость по x прежняя, а по y уменьшаем в два раза. 
            Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, Rigidbody.velocity.y * 0.5f);

        }

        Animator.SetBool(IsGroundKey, _isGrounded);

        Animator.SetBool(IsRunningKey, Direction.x != 0);

        Animator.SetFloat(VerticalVelocity, Rigidbody.velocity.y);

        UpdateSpriteDirection();
    }

    private void UpdateSpriteDirection()
    {
        if (Direction.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        else if (Direction.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public virtual void TakeDamage()
    {
        Animator.SetTrigger(Hit);
        Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, _damageJumpSpeed);

    }

    public virtual void Attack()
    {
        Animator.SetTrigger(AttackKey);
    }

    public void OnAttack()
    {
        //_attackRange.Check(); 
        // _attackRange.Check();
        var gos = _attackRange.GetObjectsInRange();
        foreach (var go in gos)
        {
            var hp = go.GetComponent<HealthComponent>();

            // ���� �������� �� ���� � ���� ��� Enemy
            if (hp != null && go.CompareTag("Enemy"))
            {
                // �� ��������� �������� � ������� �� �������
                hp.ModifyHealth(_damageForEnemy);
            }
        }
    }
}
