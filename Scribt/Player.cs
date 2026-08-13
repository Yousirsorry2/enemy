using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;


public class Player : MonoBehaviour

{
    public int damage = 10;
    public float MaxdamageCooldownNormal = 1f;
    public float MindamageCooldownNormal = 1f;
    public float damageCooldownNormal;
    public float damageCooldownSkill = 5f;
    public float damageRadius = 5f;

    public GameObject EffectSword;
    public GameObject[] skill;
    public LayerMask enemyLayer; // Set to "Enemy" layer in Inspector

    public bool attack = false;

    private float lastDamageTime;
    private float lastSkillTime;
    void Start()
    {
        damageCooldownNormal = UnityEngine.Random.Range(MindamageCooldownNormal, MaxdamageCooldownNormal);
        

    }
    void Update()
    {
        if (Time.time >= lastDamageTime + damageCooldownNormal)
        {
            
            ApplyAOEDamage();
            lastDamageTime = Time.time;
        }
    }

    void ApplyAOEDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, damageRadius, enemyLayer);
        if (hitColliders.Length == 0)
        {
            if(attack)
            attack = false;
        }
        if (hitColliders.Length >= 1)
        {
            attack = true;
            Instantiate(EffectSword, this.transform.position, Quaternion.identity);
        }
        
        if (hitColliders.Length > 4)
        {
            if (Time.time >= lastSkillTime + damageCooldownSkill)
            {
                SkillActivate();
                lastSkillTime = Time.time;
            }
        }
        
        foreach (Collider enemy in hitColliders)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                
                health.TakeDMG(damage);
            }
        }
        
    }

    // Optional: Draw AOE range in Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }

    private void SkillActivate()
{
    if (skill.Length > 0)
    {
        GameObject skillToCast = skill[UnityEngine.Random.Range(0, skill.Length)];
        Instantiate(skillToCast, transform.position, Quaternion.identity);
    }
}

}
