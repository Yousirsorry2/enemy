using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAfter : MonoBehaviour

{
    // Start is called before the first frame update

    public GameObject obj;
    private GameManager gameManager;
    public int Time = 5;
    void Start()
    {
        if (obj == null)
            obj = this.gameObject;
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        gameManager.SpawnDelaye(obj, Time);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
