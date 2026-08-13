using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnLockSkill : MonoBehaviour
{
    // Start is called before the first frame update

    public int Time = 0;
    public int wave;
    public WaveSpawn waveSpawn;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (waveSpawn.currentWave >= wave-1)
        {
            this.gameObject.SetActive(false);
        }
        
    }
}
