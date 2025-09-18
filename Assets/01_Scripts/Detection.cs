using UnityEngine;

public class Detection : MonoBehaviour
{
    public Rigidbody2D trapBox; 
    public int damageAmount = 999; 

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;
            trapBox.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
