using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Vector3 direction;
    [SerializeField] float speed = 10f;

    void Start()
    {
        StartCoroutine(DeleteBullet());
    }

    IEnumerator DeleteBullet()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        transform.position += direction * speed * Time.fixedDeltaTime;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            ITakeDamage enemy = collision.gameObject.GetComponent<ITakeDamage>();
            if (enemy != null)
            {
                enemy.TakeDamage(10f);
                Destroy(gameObject);
            }
        }
    }
}
