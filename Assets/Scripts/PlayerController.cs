using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Attack Configuration")]
    [SerializeField] private Transform hitBoxSword;
    [SerializeField] private float attackRange = 1f;

    [Header("Life Configuration")]
    [SerializeField] private float life = 100f;
    [SerializeField] private UnityEvent<float> onLifeChanged;
    [SerializeField] private Transform gameOverLimit;
    [SerializeField] private UnityEvent onPlayerDeathUI;

    [Header("Special Attack Configuration")]
    [SerializeField] private float specialAttackCooldown = 15f;
    [SerializeField] private UnityEvent<float> onSpecialAttackCooldownChanged;
    [SerializeField] private GameObject specialAttackShuriken;

    private bool _isInvincible = false;

    private MovementController _movementController;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody2D;

    private Color _originalColor;

    private void Awake()
    {
        _movementController = GetComponent<MovementController>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _originalColor = _spriteRenderer.color;

        if (specialAttackShuriken == null)
        {
            Debug.LogWarning("Special Attack Shuriken is not assigned in the inspector.");
        }
    }

    private void Start()
    {
        onLifeChanged?.Invoke(life / 100f);
        onSpecialAttackCooldownChanged?.Invoke(specialAttackCooldown / 100f);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateRawMove();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }

    private void OnDrawGizmosSelected()
    {
        if (hitBoxSword == null)
            return;

        Gizmos.DrawWireSphere(hitBoxSword.position, attackRange);
    }

    private void UpdateRawMove()
    {
        Vector2 rawMove = Vector2.zero;

        if (Keyboard.current.aKey.isPressed)
        {
            rawMove += Vector2.left;
            hitBoxSword.position = _rigidbody2D.position + new Vector2(-0.2f, 0f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            rawMove += Vector2.right;
            hitBoxSword.position = _rigidbody2D.position + new Vector2(0.2f, 0f);
        }

        _movementController.SetdesiredMove(rawMove);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _movementController.MustJump();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _movementController.MustPunch();

            if (specialAttackCooldown >= 100f)
            {
                GameObject shuriken = Instantiate(specialAttackShuriken, transform.position, Quaternion.identity);
                Shuriken shurikenScript = shuriken.GetComponent<Shuriken>();
                if (shurikenScript != null)
                {
                    float direction = _spriteRenderer.flipX ? -1f : 1f;
                    shurikenScript.SetDirection(direction);
                }

                specialAttackCooldown = 0f;
                onSpecialAttackCooldownChanged?.Invoke(specialAttackCooldown / 100f);
            }

            Attack();
        }
    }

    private void Attack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(hitBoxSword.position, attackRange);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                if (specialAttackCooldown >= 100f)
                {
                    enemyController.TakeDamage(3);
                    continue;
                }

                specialAttackCooldown += 15f;
                onSpecialAttackCooldownChanged?.Invoke(specialAttackCooldown / 100f);
                enemyController.TakeDamage(1);
            }
        }
    }

    private void FixedUpdate()
    {
        if (transform.position.y < gameOverLimit.position.y)
        {
            onPlayerDeathUI?.Invoke();
            _movementController.IsDead();
        }
    }

    public void TakeDamage(float damage = 20f)
    {
        if (!_isInvincible)
        {
            StartCoroutine(GetHurted(3.5f, damage));
        }
    }

    private IEnumerator GetHurted(float duration, float damage = 20f)
    {
        life -= damage;
        onLifeChanged?.Invoke(life / 100f);

        specialAttackCooldown += 10f;
        onSpecialAttackCooldownChanged?.Invoke(specialAttackCooldown / 100f);

        if (life <= 0f)
        {
            _movementController.IsDead();
            onPlayerDeathUI?.Invoke();
        }
        else
        {
            _spriteRenderer.color = Color.red;
            _isInvincible = true;
            yield return new WaitForSeconds(duration);
            _isInvincible = false;
            _spriteRenderer.color = _originalColor;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Traps"))
        {
            TakeDamage(50f);
        }

        if (collision.gameObject.name == "Grid" || collision.gameObject.name == "Platform")
        {
            _movementController.ResetJumps();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Traps"))
        {
            TakeDamage(50f);
        }
    }
}
