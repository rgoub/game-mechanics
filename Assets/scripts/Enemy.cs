using UnityEngine;

public class Enemy : MonoBehaviour
{

    public Animator animator;

    public int maxHealth = 100;
    int currentHealth;
    public bool isDead = false;

    public int enemiesLeft = 3;

    public Spawner spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        //hurt animiation
        animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy died");

        isDead = true;

        //die animation
        animator.SetBool("IsDead", true);

        //disable enemy
        this.enabled = false;
        GetComponent<Rigidbody2D>().isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        //spawn next enemy
        spawner.GetComponent<Spawner>().SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
