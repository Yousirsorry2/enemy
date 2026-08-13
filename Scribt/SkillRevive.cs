using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillRevive : MonoBehaviour
{
    // Start is called before the first frame update

    private GameObject[] soul;
    public GameObject[] PrefabeToRev;

    public GameObject effect;
    private string Type;
    void Start()
    {
        soul = GameObject.FindGameObjectsWithTag("Soul");
        foreach (GameObject element in soul)
        {
            Type = element.GetComponent<Soul>().Type;
            foreach (GameObject type in PrefabeToRev)
            {
                if (Type == type.GetComponent<EnemyHealth>().TypeThis)
                {
                    
                    Instantiate(effect, element.transform.position, Quaternion.identity);
                    StartCoroutine(WaitSpawn(type, element.transform.position, 5));
                    Destroy(element);
                    break;
                }
            }
        }
        

    }

    IEnumerator WaitSpawn(GameObject obj, Vector3 element, int time)
    {
        yield return new WaitForSeconds(time);
        Instantiate(obj, element, Quaternion.identity);
        
    }

}
