using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Player : MonoBehaviour
{
    public float moveSpeed = 4f;             
    public float life = 1f;                   
    public float jump = 5f;                  
    public float longitudRaycast = 0.1f;      
    public LayerMask capaSuelo;              

    private bool enSuelo;                    
    private Rigidbody2D rb;

    public GameObject gameover;

    void Start()
    {
       
        rb = GetComponent<Rigidbody2D>();
        
    }

    void Update()
    {
        Movement();
        gameover.SetActive(false);
    }

    void Movement()
    {
        // Movimiento horizontal
        float x = Input.GetAxis("Horizontal"); // -1 (izquierda), 0 (quieto), 1 (derecha)
        rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);

       
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);
        enSuelo = hit.collider != null;

        if (enSuelo && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector2(0f, jump), ForceMode2D.Impulse);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }
    public void Damage(int damage)
    {
        life -= damage;
        if (life <= 0)
        {
            
            gameover.SetActive(true);
            //Destroy(gameObject);
            Invoke("Restart",2f);
            gameObject.SetActive(false);

        }
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
