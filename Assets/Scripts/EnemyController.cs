using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private int life = 1;

    [Header("Detection")]
    [SerializeField] private float playerDetectionRange = 6f;
    [SerializeField] private float groundCheckDistance = 0.6f;
    [SerializeField] private float groundCheckOffsetX = 0.5f;
    [SerializeField] private float groundCheckOffsetY = -0.27f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask playerLayer;

    protected Rigidbody2D rb2D;
    protected Animator animator;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private int _movementDirection = 0; // -1 left, 1 right, 0 stopped

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    // Update is called once per frame
    private void Update()
    {
        _movementDirection = GetMovementDirection();

        bool hasGround = HasGroundAhead(_movementDirection);

        Debug.Log($"Dir: {_movementDirection} | Ground: {hasGround}");

        float velocityX = (hasGround && _movementDirection != 0) ? _movementDirection * walkSpeed : 0f;

        rb2D.linearVelocity = new Vector2(velocityX, rb2D.linearVelocity.y);
        if (velocityX != 0f)
            _spriteRenderer.flipX = velocityX < 0;
    }

    /// <summary>
    /// Lanza dos raycasts horizontales (izquierda y derecha) para detectar al jugador.
    /// Devuelve -1 si el jugador está a la izquierda, 1 si está a la derecha, 0 si no se detecta.
    /// </summary>
    private int GetMovementDirection()
    {
        Vector2 origin = rb2D.position;

        // Si playerLayer no está configurado, buscar en todas las capas
        int mask = playerLayer.value != 0 ? playerLayer.value : Physics2D.AllLayers;

        RaycastHit2D hitLeft = Physics2D.Raycast(origin, Vector2.left, playerDetectionRange, mask);
        RaycastHit2D hitRight = Physics2D.Raycast(origin, Vector2.right, playerDetectionRange, mask);

        if (hitLeft.collider != null && hitLeft.collider.GetComponent<PlayerController>() != null)
            return -1;

        if (hitRight.collider != null && hitRight.collider.GetComponent<PlayerController>() != null)
            return 1;

        return 0;
    }

    /// <summary>
    /// Lanza un raycast hacia abajo desde el borde frontal del enemigo para verificar que hay suelo.
    /// </summary>
    private bool HasGroundAhead(int direction)
    {
        if (direction == 0) return true;
        if (groundLayer.value == 0) return true;

        Vector2 checkOrigin = rb2D.position + new Vector2(direction * groundCheckOffsetX, -0.4f);
        Collider2D hit = Physics2D.OverlapCircle(checkOrigin, 0.2f, groundLayer);

        Debug.Log($"OverlapCircle at {checkOrigin} | Hit: {hit} | Layer: {groundLayer.value}");

        return hit != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 origin = transform.position;

        // Raycasts de detección de jugador
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(origin, Vector2.left * playerDetectionRange);
        Gizmos.DrawRay(origin, Vector2.right * playerDetectionRange);

        // Raycasts de suelo
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(-groundCheckOffsetX, -0.4f), 0.2f);
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(groundCheckOffsetX, -0.4f), 0.2f);
    }

    public void TakeDamage(int damage)
    {
        life -= damage;
        StartCoroutine(GetHurted(0.3f));
        if (life <= 0)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator GetHurted(float duration)
    {
        _spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(duration);
        _spriteRenderer.color = _originalColor;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Shuriken shuriken = collision.GetComponent<Shuriken>();
        if (shuriken != null)
        {
            TakeDamage(4);
        }
    }
}
