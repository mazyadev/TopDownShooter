using UnityEngine;

public class hpbox : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ITakeDamage player = collision.gameObject.GetComponent<ITakeDamage>();
            player.AddHp(25);
            Destroy(gameObject);
        }
    }
}
