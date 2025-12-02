using UnityEngine;

public class ForestDoor: MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //is the player colliding with door
        if (collision.CompareTag("Player"))
        {
                //go to next level if gem is acquired
                SceneController.instance.LoadScene("URP2DSceneTemplate");   
        }
    }
}
