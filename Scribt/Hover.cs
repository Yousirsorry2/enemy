using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hover : MonoBehaviour
{
    // Start is called before the first frame update

    public bool Con = false;
    public GameObject Status;
    private bool over = false;
    private CameraControl main;
    private GameManager gameManager;
    private 
    void Start()
    {
        if(Status != null)
        Status.SetActive(false);
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        main = GameObject.FindWithTag("MainCamera").GetComponent<CameraControl>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && over)
        {
            main.Onclick(this.gameObject);
            gameManager.ChangeControl(this.gameObject);
            
        }
    }

    private void OnMouseEnter()
    {
        over = true;
        if(Status!=null)
        Status.SetActive(true);
    }

    private void OnMouseExit()
    {
        over = false;
        if(Status!=null && !Con)
        Status.SetActive(false);
    }
}
