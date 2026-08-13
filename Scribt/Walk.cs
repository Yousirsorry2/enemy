using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Walk : MonoBehaviour
{
    public GameObject target;
    private NavMeshAgent navmeshAgent;
    private Hover hover;
    public float stopDistance = 5f;
    public float fleeDistance = 3f;
    public float chaseDistance = 7f;
    public float holdTime = 3f;

    public bool Lock = false;

    public bool walking = false;
    public string Parameters = " ";
    public Animator animator;
    private GameManager gameManager;
    

    void Start()
    {
        navmeshAgent = GetComponent<NavMeshAgent>();
        hover = GetComponent<Hover>();
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player");
        }
    }

    void Update()
    {
        if (Time.frameCount % 15 == 0 || hover.Con || target == null)
            target = gameManager.Nearest(this.gameObject);
        
        if (target == null) return;
        if (hover.Con)
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                Lock = !Lock;
            }

            Trolling();

        }
        else
        {
            if(target != null)
            Walking();
        }
        if (animator != null && Parameters != " ")
        {
            animator.SetBool(Parameters, walking);
        }
        

    }
    
    private void Walking()
    {
        if (Lock) return;
        float distance = Vector3.Distance(transform.position, target.transform.position);
        walking = true;
        if (distance < fleeDistance)
        {
            // หนีออกจาก player
            Vector3 dirToTarget = transform.position - target.transform.position;
            Vector3 fleePosition = transform.position + dirToTarget.normalized * stopDistance;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(fleePosition, out hit, 5f, NavMesh.AllAreas))
            {
                navmeshAgent.SetDestination(hit.position);
            }
        }
        else if (distance > chaseDistance)
        {
            // ไล่ตาม player
            navmeshAgent.SetDestination(target.transform.position);
        }
        else if (distance > stopDistance)
        {
            // เดินเข้าไปใกล้ (แต่ไม่เกิน stopDistance)
            navmeshAgent.SetDestination(target.transform.position);
        }
        else
        {
            // อยู่ในระยะที่ต้องหยุด
            navmeshAgent.ResetPath();
            walking = false;
        }
    }

    private void Trolling()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;

            if (Physics.Raycast(ray, out hitInfo))
            {
                // ตรวจสอบว่าจุดที่คลิกอยู่บน NavMesh หรือไม่
                NavMeshHit navHit;
                if (NavMesh.SamplePosition(hitInfo.point, out navHit, 1.0f, NavMesh.AllAreas))
                {
                    navmeshAgent.SetDestination(navHit.position);
                    walking = true;
                }
            }
        }
        if (navmeshAgent.remainingDistance <= navmeshAgent.stoppingDistance && !navmeshAgent.pathPending)
        {
            walking = false;
        }
    }
}
