using UnityEngine;
using TMPro;

public class DisplayMessageKing : MonoBehaviour
{
    //reference to text mesh pro
    public TextMeshProUGUI text;

    private void Start()
    {
        //dont show the text initially
        text.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //is the player colliding with the king
        if (collision.CompareTag("Player"))
        {
            text.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //is the player not colliding with the king anymore
        if (collision.CompareTag("Player"))
        {
            text.gameObject.SetActive(false);
        }
    }
}
