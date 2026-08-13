using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMinoin : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject[] AllPosition;
    public GameObject PrefabeMinion;
    public float DelayLoop = 5f;

    public bool Loop = false;
    void Start()
    {
        if (Loop)
        {
            InvokeRepeating("Spawn", 0, DelayLoop);
        }
        Spawn();
    }

    public void Spawn()
    {
        foreach (GameObject Position in AllPosition)
        {
            if(PrefabeMinion!= null)
            Instantiate(PrefabeMinion, Position.transform.position, Quaternion.identity);
        }
    }

    // Update is called once per frame


}
