using UnityEngine;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
    public int currentHealth = 10;
    public TMP_Text health;

    void Start()
    {
        health.text = "Health: " + currentHealth;

    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        Debug.Log("New health: " + currentHealth);
        // Ýstersen burada saðlýk barý güncellemesi yapabilirsin
        health.text = "Health: " + currentHealth;
    }
}
