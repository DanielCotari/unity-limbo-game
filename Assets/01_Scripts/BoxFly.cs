using UnityEngine;

public class BoxFly : MonoBehaviour
{
    public int damageAmount = 10;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Player player = collision.collider.GetComponent<Player>();
            if (player != null)
            {
                player.Damage(damageAmount);
            }
        }
    }
}
