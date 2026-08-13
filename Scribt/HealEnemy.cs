using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealEnemy : MonoBehaviour
{
    // Start is called before the first frame update
        public int damage = 10;
    public float damageCooldown = 1f;
    public float damageRadius = 5f;
    public LayerMask enemyLayer; // Set to "Enemy" layer in Inspector

    private float lastDamageTime;
    public GameObject EffectWhenAttack;

    public bool EffectAtPlayer;
    private GameObject Player;

    void Start()
    {
        if (EffectAtPlayer)
        {
            Player = GameObject.FindWithTag("Player");
        }
        else
        {
            Player = this.gameObject;
        }
        
    }
    void Update()
    {
        if (Time.time >= lastDamageTime + damageCooldown)
        {
            ApplyAOEDamage();
            lastDamageTime = Time.time;
        }
    }

    void ApplyAOEDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, damageRadius, enemyLayer);

        foreach (Collider enemy in hitColliders)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.Heal(damage);
            }
        }
    }

    // Optional: Draw AOE range in Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}
