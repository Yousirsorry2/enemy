using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAnimControl : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator animator;
    private PlayerWalk playerWalk;
    private Player player;
    void Start()
    {
        player = GetComponent<Player>();
        playerWalk = GetComponent<PlayerWalk>();
    }

    // Update is called once per frame
    void Update()
    {

        
        animator.SetBool("IsAttacking", player.attack);
        if (player.attack)
        {
            animator.SetBool("IsWalking", false);
        }
        else
        {
            animator.SetBool("IsWalking", playerWalk.walking);
        }
        
    }
}
