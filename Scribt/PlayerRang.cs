using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRang : MonoBehaviour

{
    public GameObject projectilePrefab; // ลูกธนูหรือลูกไฟ
    public Transform firePoint;         // จุดยิง (เช่นมือ/ปากของศัตรู)
    public float attackRange = 15f;
    public float attackCooldown = 2f;
    public float projectileSpeed = 20f;
    

    public float timeLeft;

    public bool shoot = true;
    private GameObject player;


    private GameManager gameManager;
    private float lastAttackTime;

    void Start()
    {
        if (firePoint == null)
            firePoint = this.gameObject.transform;
            
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
    }

    void Update()
    {
        if (Time.frameCount % 30 == 0)
        player = gameManager.Nearest(this.gameObject,"Enemy");

        if (player == null)
        {
            player = GameObject.FindWithTag("HeartStone");
        }
        
        transform.LookAt(player.transform.position);
        float distance = Vector3.Distance(transform.position, player.transform.position);
        timeLeft = (lastAttackTime + attackCooldown) - Time.time;

        if (distance <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            if (shoot)
            {
                Shoot();
            }
            else
            {
                Spawn();
            }

            lastAttackTime = Time.time;
        }

        if (timeLeft > 0)
        {
            timeLeft = Mathf.Ceil(timeLeft);
        }
    }

    void Shoot()
    {
        Vector3 direction = (player.transform.position - firePoint.position).normalized;

        GameObject arrow = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
        Rigidbody rb = arrow.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = direction * projectileSpeed;
        }
    }

    
    void Spawn()
    {
        Instantiate(projectilePrefab, player.transform.position, Quaternion.identity);
    }
}
