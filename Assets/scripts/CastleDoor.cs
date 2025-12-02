using UnityEngine;

public class CastleDoor: MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //is the player colliding with door
        if (collision.CompareTag("Player"))
        {
            //check if player is powered up (has gem required for next level)
            PlayerCombat playerCombat = collision.GetComponent<PlayerCombat>();

            Debug.Log(playerCombat);

            if (playerCombat.poweredUp)
            {
                //go to next level if gem is acquired
                SceneController.instance.LoadScene("Treasury");
            }
            
        }
    }
}
