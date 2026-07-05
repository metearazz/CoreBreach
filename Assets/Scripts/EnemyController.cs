using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy References")]
    Rigidbody2D rb;
    public Transform player;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Enemy Settings")]
    public float health;
    public float maxHealth = 100f;
    public float moveSpeed = 2f;

    void Start()
    {
        health = maxHealth;
        rb = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        if (player != null)
        {
            // 1. Calculate direction towards player
            Vector2 direction = (player.position - transform.position);

            // normalize ( 1 or -1)
            direction = direction.normalized;
            print("direction: " + direction);

            // 3. follow player
            rb.linearVelocity = direction * moveSpeed;



            //Flip enemy sprite based on movement direction
            if (direction.x > 0f) spriteRenderer.flipX = false;
            else spriteRenderer.flipX = true;
        }
    }

    public void TakeDamage(float damage)
    {
        animator.SetTrigger("TakeDamage");
        health -= damage;
        if (health <= 0) Destroy(gameObject, 0.1f);
    }

    public void ApplyKnockBack()
    {
        rb.AddForce(Vector2.left * 500f);
    }
}
