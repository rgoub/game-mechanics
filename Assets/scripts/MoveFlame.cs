using UnityEngine;

public class MoveFlame : MonoBehaviour
{
    //flame damage
    public int flameDamage = 50;

    private Rigidbody2D myRigid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigid = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        myRigid.AddForce(this.transform.right * 5f);
    }

    void OnCollisionEnter2D (Collision2D collision)
    {
        Debug.Log("Hit" + collision.gameObject.tag);

        //if it hits enemy tag
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();

            if (enemy != null) { 
                enemy.TakeDamage(flameDamage);  
            }
        }

        //delete flame after hit
        Destroy(gameObject);
    }
}
