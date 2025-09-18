using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    public float Speed = 10f;
    public int damage = 1;

    void Update()
    {
        Vector2 dir = transform.localScale.x > 0 ? transform.right : -transform.right;
        transform.Translate(Time.deltaTime * Speed * dir);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player life))
        {
            life.Damage(damage);
            Destroy(gameObject);
        }
    }
}
