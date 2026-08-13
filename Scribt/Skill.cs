using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    // Start is called before the first frame update
        public GameObject prefabskill;
    private Hover hover;
    private float lastAttackSkill;
    public int cooldown = 10;

    public float cooldownText;
    public bool Melee = true;
    private GameObject player;
    private GameManager gameManager;
    public float timeLeft;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        if (!Melee)
        {
            player = GameObject.FindWithTag("Player");
        }
        else
        {
            player = this.gameObject;
        }

        hover = GetComponent<Hover>();
        
    }

    // Update is called once per frame
    void Update()
    {
            if (Time.frameCount % 30 == 0 && !Melee)
            player = gameManager.Nearest(this.gameObject);
        
        timeLeft = (lastAttackSkill + cooldown) - Time.time;
        if (hover.Con && Input.GetKeyDown(KeyCode.Q) && Time.time >= lastAttackSkill + cooldown)
        {
            Instantiate(prefabskill, player.transform.position, Quaternion.identity);
            lastAttackSkill = Time.time;
        }
        if (timeLeft > 0)
        {
            cooldownText =  timeLeft; 
        }
        else
        {
            cooldownText = 0;
        }
    }
}
