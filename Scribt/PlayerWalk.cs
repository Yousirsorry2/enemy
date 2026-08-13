using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerWalk : MonoBehaviour
{

    public float distan = 90f;
    private NavMeshAgent navAgent;
    private GameObject[] enemy;

    private GameObject HeartSlime;
    private GameManager gameManager;
    public bool walking = false; // for anim 🔥🔥

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        HeartSlime = GameObject.FindGameObjectWithTag("HeartStone");
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Time.frameCount % 30 == 0)
        {
                RandomTargetNear();
        }
        

        if (navAgent.remainingDistance <= navAgent.stoppingDistance && !navAgent.pathPending)
        {
            walking = false;
        }
    }

    private void RandomTargetNear()
    {
        enemy = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemy.Length == 0)
        {
            navAgent.SetDestination(HeartSlime.transform.position);
            walking = true;
            return;
        }

        float shortestDistance = float.MaxValue;
        GameObject closestEnemy = null;
        
        foreach (GameObject item in enemy)
        {
            float distance = Vector3.Distance(item.transform.position, transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closestEnemy = item;
            }
        }

        if (closestEnemy != null)
        {
            if (Vector3.Distance(closestEnemy.transform.position, this.transform.position) > Vector3.Distance(HeartSlime.transform.position, this.transform.position) + distan)
            {
                navAgent.SetDestination(HeartSlime.transform.position);
            }
            else
            {
                navAgent.SetDestination(closestEnemy.transform.position);
            }
            walking = true;
        }
        
    }
}
