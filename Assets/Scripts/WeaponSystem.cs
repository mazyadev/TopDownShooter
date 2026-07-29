using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class WeaponSystem : MonoBehaviour
{
    public GameObject Player;
    public GameObject Bullet;
    [SerializeField] float radius = 5;
    [SerializeField] float rotationOffset = 90f;
    private Camera cam;
    void Awake()
    {
        cam = Camera.main;
    }
    void Update()
    {
        
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = Mathf.Abs(cam.transform.position.z);
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(screenPos);
        mouseWorldPos.z = 0;

        
        Vector3 direction = (mouseWorldPos - Player.transform.position).normalized;

        transform.position = Player.transform.position + direction * radius;
        float angleRad = Mathf.Atan2(direction.y, direction.x);
        float angleDeg = angleRad * Mathf.Rad2Deg;
        
        transform.rotation = Quaternion.Euler(0, 0, angleDeg-rotationOffset);


        // стрельба

        if (Input.GetMouseButtonDown(0))
        {
            GameObject NewBullet = Instantiate(Bullet);
            NewBullet.transform.position = transform.position;
            NewBullet.GetComponent<Bullet>().direction = direction;
            NewBullet.transform.rotation = Quaternion.Euler(0, 0, angleDeg - rotationOffset);
        }
    }
}
