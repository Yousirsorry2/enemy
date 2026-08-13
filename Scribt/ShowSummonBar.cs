using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowSummonBar : MonoBehaviour
{
    private Vector3 original;
    public GameObject obj;   // จุดปลายทางเมื่อ Show
    public GameObject obj2;  // สิ่งที่จะเคลื่อนที่
    public float smooth = 5f;

    private bool isShowing = false;

    void Start()
    {
        original = obj2.transform.position;
    }

    void Update()
    {
        if (isShowing)
        {
            obj2.transform.position = Vector3.Lerp(obj2.transform.position, obj.transform.position, Time.deltaTime * smooth);
        }
        else
        {
            obj2.transform.position = Vector3.Lerp(obj2.transform.position, original, Time.deltaTime * smooth);
        }
    }

    public void Show()
    {
        isShowing = !isShowing;
    }

    
}
