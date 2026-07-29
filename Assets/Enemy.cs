using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, ITakeDamage
{
    public GameObject Player;
    [SerializeField] private float speed = 15;
    [SerializeField] private GameObject Bullet;
    [SerializeField] private GameObject HPbox;

    public float hp { get; set; } = 100;
    public event Action TakeDamageAction;

    void Start()
    {
        // Автоматический поиск игрока на сцене по тегу (чтобы не перетаскивать вручную)
        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }

        if (Player != null)
        {
            StartCoroutine(AutoShoot());
        }
        else
        {
            Debug.LogError($"Игрок с тегом 'Player' не найден на сцене для {gameObject.name}!");
        }
    }

    public void TakeDamage(float amount)
    {
        hp -= amount;
        TakeDamageAction?.Invoke();
        if (hp <= 0)
        {
            GameObject HPBOX = Instantiate(HPbox);
            HPBOX.transform.position = transform.position;
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, Player.transform.position, speed * Time.deltaTime);
        }
    }
      IEnumerator AutoShoot()
    {
        WaitForSeconds delay = new WaitForSeconds(2f);

        while (true)
        {
            Shoot(); // 1. Вызываем метод стрельбы
            yield return delay; 
        }
    }

    void Shoot()
    {
        if (Bullet == null || Player == null) return;

        GameObject NewBullet = Instantiate(Bullet, transform.position, Quaternion.identity);
        
        // 2. ВОТ ЗДЕСЬ НАХОДИТСЯ direction:
        // Вычисляем направление от Врага к Игроку в момент выстрела
        Vector3 direction = (Player.transform.position - transform.position).normalized;
        
        // Передаем это направление в компонент пули
        if (NewBullet.TryGetComponent<BulletEnemy>(out BulletEnemy bulletComponent))
        {
            bulletComponent.direction = direction; 
        }

        // Поворачиваем пулю по направлению полета
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        NewBullet.transform.rotation = Quaternion.Euler(0, 0, angle-90f);
    }

    public void AddHp(float amount)
    {
        throw new NotImplementedException();
    }
}