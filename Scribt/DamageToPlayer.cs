using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageToPlayer : MonoBehaviour
{
    public int damage = 10;
    public float damageCooldown = 1f;
    public float damageRadius = 5f;
    private LayerMask playerLayer ;
    public GameObject EffectWhenAttack;
    private GameManager gameManager;

    public bool AOE = true;

    public GameObject closestEnemy;
    private float lastDamageTime;
    public GameObject Check = null;

    void Start()
    {
        playerLayer = 1 << LayerMask.NameToLayer("Player");
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        closestEnemy = gameManager.Nearest(this.gameObject);
        if (Check == null)
        {
            Check = this.gameObject;
        }
    }

    void Update()
    {
        
        closestEnemy =  gameManager.Nearest(Check);
        if (Time.time >= lastDamageTime + damageCooldown)
        {
            if (AOE)
            {
                ApplyAOEDamage();
            }
            else
            {
                ApplySigDamage();
            }

            lastDamageTime = Time.time;
        }
    }
    void ApplySigDamage()
{
        

    if (closestEnemy != null)
    {
        PlayerHealth health = closestEnemy.GetComponent<PlayerHealth>();
        if (health != null)
        {
            if (EffectWhenAttack != null)
                Instantiate(EffectWhenAttack, transform.position, Quaternion.identity);

            health.TakeDMG(damage);
        }
    }
}

    void ApplyAOEDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, damageRadius, playerLayer);

        foreach (Collider enemy in hitColliders)
        {
            PlayerHealth health = enemy.GetComponent<PlayerHealth>();
            if (health != null)
            {
                if(EffectWhenAttack != null)
                Instantiate(EffectWhenAttack, this.transform.position, Quaternion.identity);
                
                health.TakeDMG(damage);
            }
        }
    }

    // Optional: Draw AOE range in Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}
