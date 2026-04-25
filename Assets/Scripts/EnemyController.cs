using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private int life = 1;

    protected Rigidbody2D rb2D;
    protected Animator animator;
    
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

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
        rb2D.linearVelocity = new Vector2(-1 * walkSpeed, rb2D.linearVelocity.y);
        _spriteRenderer.flipX = rb2D.linearVelocity.x < 0;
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
