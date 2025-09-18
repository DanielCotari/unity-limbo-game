using UnityEngine;

public class Coin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //public int coinsCount = 0;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //coinsCount++;
            //Debug.Log("Monedas comidas: "+ coinsCount);
            ControllerLevel control = FindObjectOfType<ControllerLevel>();
            if (control != null)
            {
                control.addPoint();
            }
            Destroy(gameObject);
        }

    }
}
