using UnityEngine;

public class PickupCrown : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //is the player colliding with crown
        if (collision.CompareTag("Player"))
        {
            //go to next level if gem is acquired
            SceneController.instance.LoadScene("TheEnd");
        }
    }
}
