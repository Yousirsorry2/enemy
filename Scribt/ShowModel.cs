using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowModel : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] Model;
    public GameObject target;
    public float time = 5f;
    private Vector3 save ;
    public int index = 0;
    void Start()
    {
        StartCoroutine(Loop());
    }

    // Update is called once per frame
    IEnumerator Loop()
    {
        while (true)
        {
            save = Model[index].transform.position;
            Model[index].transform.position = target.transform.position;

            yield return new WaitForSeconds(time);
            Model[index].transform.position = save;
            index++;
            
            if (index >= Model.Length)
            {
                index = 0;
            }
        }
    }
}
