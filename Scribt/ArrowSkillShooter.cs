using UnityEngine;
using System.Collections;

public class ArrowSkillShooter : MonoBehaviour
{
    [Header("Arrow Settings")]
    public GameObject arrowPrefab;
    public Transform firePoint;
    public int MaxArrowCount = 5;
    private int arrowCount;
    public float spreadAngle = 30f;
    public float arrowSpeed = 10f;
    public float delayBetweenArrows = 0.1f;

    private GameManager gameManager;
    private Skill skill;
    private Hover hover;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        skill = GetComponent<Skill>();
        hover = GetComponent<Hover>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && skill.timeLeft <= 0 && hover.Con)
        {
            arrowCount = MaxArrowCount;
            UseArrowSkill();
        }
    }
    public void UseArrowSkill()
    {
        StartCoroutine(ShootArrowSpread());
    }

    private IEnumerator ShootArrowSpread()
    {
        GameObject player = gameManager.Nearest(this.gameObject);
        if (player == null) yield break;

        Vector3 baseDirection = (player.transform.position - firePoint.position).normalized;
        
        for (int i = 0; i < arrowCount; i++)
        {
            float angleOffset = Random.Range(0,spreadAngle);
            Quaternion rotation = Quaternion.AngleAxis(angleOffset, Vector3.up);
            Vector3 shootDirection = rotation * baseDirection;

            GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
            Rigidbody rb = arrow.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = shootDirection * arrowSpeed;
            }

            yield return new WaitForSeconds(delayBetweenArrows);
        }
    }
}
