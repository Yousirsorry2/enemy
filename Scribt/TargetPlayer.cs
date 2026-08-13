using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TargetPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    // 
    // 
    private Transform Player = null;
    public float testx;
    public float testz;
    public DamageToPlayer damageToPlayer;
    private GameManager gameManager;
    


    void Start()
    {
        damageToPlayer = GetComponent<DamageToPlayer>();
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.frameCount % 30 == 0)
        {
            Player = damageToPlayer.closestEnemy.transform;
        
            Player = damageToPlayer.closestEnemy.transform;
        
        this.transform.position = new Vector3(Player.position.x + testx ,Player.position.y,Player.position.z + testz);
        }
            
    }
}
