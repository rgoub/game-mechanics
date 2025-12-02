using UnityEngine;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    public Animator animator;
    private Rigidbody2D rb;

    //attack stats
    public Transform attackPoint;
    public float attackRange = 2f;
    public int attackDamage = 20;
    public LayerMask playerLayers;

    //for scaling when flipping sprite
    private Vector3 originalScale;

    public float moveSpeed = 5f;

    private Enemy enemy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy = GetComponent<Enemy>();
        originalScale = transform.localScale;

        StartCoroutine(AttackAndMove());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator AttackAndMove()
    {
        //keep attacking until death
        while (true)
        {
            //wait 2 seconds before attacking
            yield return new WaitForSeconds(2);

            //stop if enemy has died
            if(enemy.isDead)
            {
                //breaks the loop
                yield break;
            }

            //move random direction
            float moveX = Random.Range(-1f, 1f);
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

            //flip sprite
            if (moveX != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(moveX) * Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }

            //walk in random direction
            animator.SetBool("IsEnemyRunning", moveX != 0);

            //play attack animation
            animator.SetTrigger("EnemyAttacking");

            //Detect player for attack
            Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayers);

            //deal damage
            foreach(Collider2D player in hitPlayers)
            {
                player.GetComponent<PlayerCombat>().TakeDamage(attackDamage);
            }
        }
    }
}
