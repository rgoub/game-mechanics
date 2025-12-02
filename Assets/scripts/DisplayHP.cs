using UnityEngine;
using TMPro;

public class DisplayHP : MonoBehaviour
{
    public PlayerCombat playerCombat;

    [SerializeField] private TextMeshProUGUI displayHP;

    void Update()
    {
        displayHP.text = playerCombat.currentHealth.ToString() + " HP";
    }
}
