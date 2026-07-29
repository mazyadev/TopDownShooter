using System;
using UnityEngine;

public class PlayerLogic : MonoBehaviour, ITakeDamage
{
    [SerializeField] float speed = 15f;
    private Rigidbody2D rb;
    private Vector2 movement;

    public event Action TakeDamageAction;

    public float hp { get; set; } = 100;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime;
        float moveY = Input.GetAxisRaw("Vertical") * speed * Time.deltaTime;
        
        movement = new Vector2(moveX, moveY).normalized;
    }


    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    public void TakeDamage(float amount)
    {
        hp -= amount;
        TakeDamageAction?.Invoke();
        if (hp <= 0)
        {
            Time.timeScale = 0;
        }
    }

    public void AddHp(float amount)
    {
        hp += amount;
        hp = Mathf.Clamp(hp, 0, 100);
        TakeDamageAction?.Invoke();
    }
}

