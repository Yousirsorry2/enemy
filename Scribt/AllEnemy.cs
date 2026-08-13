using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllEnemy : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject skill;
    private GameObject[] Allenemy;
    public int max = 99;
    void Start()
    {

    }

    private void Awake()
    {
        Allenemy = GameObject.FindGameObjectsWithTag("Enemy");
        Skill();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void Skill()
    {
        int now = 0;
        foreach (var enemy in Allenemy)
        {
            if (now < max)
            {
                Instantiate(skill, enemy.transform.position, Quaternion.LookRotation(new Vector3(0,0,0)));
            }
            now++;
            

        }
    }
}
