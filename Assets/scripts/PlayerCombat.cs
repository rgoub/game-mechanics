using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;

    //layers
    public Transform attackPoint;
    public LayerMask enemyLayers;

    //player stats
    public int maxHealth = 100;
    public int currentHealth;

    //player attack stats
    public float attackRange = 0.5f;
    public int attackDamage = 20;

    //binds
    public KeyCode attackBind;
    public KeyCode shootBind;

    //objects
    public GameObject flame;

    //upgrades
    public bool poweredUp;

    //keep player/upgrades on level load
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (Input.GetKeyDown(attackBind))
        {
            Attack();
        }

        if (Input.GetKeyDown(shootBind))
        {
            Shoot();
        }
    }

    void Attack()
    {
        //play attack animation
        animator.SetTrigger("Attack");

        // detect enemies
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        //damage them
        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<Enemy>().TakeDamage(attackDamage);
        }
    }

    void Shoot()
    {
        if (!poweredUp) return;

        float direction = transform.localScale.x;

        GameObject tmpFlame = Instantiate(
            flame,
            new Vector3(transform.position.x + (1.5f * direction), transform.position.y, transform.position.z),
            Quaternion.identity
        );

        // fix flip
        if (direction < 0)
        {
            // keep original scale
            Vector3 originalScale = tmpFlame.transform.localScale;

            // flip ONLY x scale
            tmpFlame.transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);

            // rotate projectile so transform.right = left
            tmpFlame.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }



    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        //hurt animation
        animator.SetTrigger("Hurt");

        //die if you have no hp
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("You died");

        //die animation
        animator.SetBool("isDead", true);

        //disable the player
        this.enabled = false;

        //reload beginning if you die
        StartCoroutine(Respawn(2f));
    }

    IEnumerator Respawn(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneController.instance.LoadScene("URP2DSceneTemplate");
    }
}


