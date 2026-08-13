using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    public GameObject projectilePrefab; // ลูกธนูหรือลูกไฟ
    public Transform firePoint;         // จุดยิง (เช่นมือ/ปากของศัตรู)
    public float attackRange = 15f;
    public float attackCooldown = 2f;
    public float projectileSpeed = 20f;
    private Hover hover;
    public float timeLeft;

    public bool shoot = true;
    public GameObject player;


    private GameManager gameManager;
    private float lastAttackTime;

    void Start()
    {
        if (firePoint == null)
            firePoint = this.gameObject.transform;
        hover = GetComponent<Hover>();
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
    }
    void Update()
    {
        if (Time.frameCount % 30 == 0)
        player = gameManager.Nearest(this.gameObject);
        if (player == null) return;
        float distance = Vector3.Distance(transform.position, player.transform.position);
        timeLeft = (lastAttackTime + attackCooldown) - Time.time;
        if ((distance <= attackRange || hover.Con) && Time.time >= lastAttackTime + attackCooldown && (!hover.Con || (hover.Con && Input.GetKeyDown(KeyCode.Mouse0))))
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

        /* if (timeLeft > 0)
        {
            timeLeft = Mathf.Ceil(timeLeft);
        } */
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
