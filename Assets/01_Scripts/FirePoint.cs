using UnityEngine;

public class FirePoint : MonoBehaviour
{
    [Header("Detecci�n del jugador")]
    public Transform triggerController;
    public LayerMask PlayerCap;
    public Vector2 boxSize = new Vector2(3f, 2f);
    public Vector2 boxOffset = new Vector2(2f, 0f);

    [Header("Disparo")]
    public GameObject arrowPrefab;
    public Transform fireOrigin;
    public float timeFire = 2f;
    private float timeLast;

    void Update()
    {
        Vector2 boxCenter = (Vector2)triggerController.position + (Vector2)(transform.right * boxOffset.x);
        Collider2D hit = Physics2D.OverlapBox(boxCenter, boxSize, 0f, PlayerCap);

        if (hit != null && Time.time > timeLast + timeFire)
        {
            timeLast = Time.time;
            Fire();
        }
    }

    void Fire()
    {
        GameObject arrow = Instantiate(arrowPrefab, fireOrigin.position, fireOrigin.rotation);
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
      
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 boxCenter = (Vector2)triggerController.position + (Vector2)(transform.right * boxOffset.x);
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }
}
