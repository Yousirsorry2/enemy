using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    private GameObject Controlling = null;
    private GameObject Save;
    public Slider CdText;
    public Slider NormalCd;
    public Image Lock;

    public float dis = 5f;
    public float degreeZikZak = 20f;
    public float step = 15f;
    public float timer = 0f;
    public Text GhostNumber;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Controlling != null)
        {
            Skill skill = Controlling.GetComponent<Skill>();
            EnemyRangedAttack enemyRanged = Controlling.GetComponent<EnemyRangedAttack>();
            Walk walk = Controlling.GetComponent<Walk>();
            if (skill != null)
            {
                CdText.maxValue = skill.cooldown;
                CdText.value = skill.cooldownText;
            }
            else
            {
                CdText.maxValue = 1;
                CdText.value = 1;
            }
            if (enemyRanged != null)
            {
                NormalCd.maxValue = enemyRanged.attackCooldown;
                NormalCd.value = enemyRanged.timeLeft;
            }
            else
            {
                NormalCd.maxValue = 1;
                NormalCd.value = 1;
            }
            if (walk != null)
            {
                if (walk.Lock)
                {
                    Lock.color = Color.cyan;
                }
                else
                {
                    Lock.color = Color.white;
                }
            }
        }
        else
        {
            CdText.maxValue = 1;
            CdText.value = 1;
            NormalCd.maxValue = 1;
            NormalCd.value = 1;
        }
        if (GhostNumber != null)
            GhostNumber.text = "X " + GameObject.FindGameObjectsWithTag("Player").Length.ToString();

    }
    public void ChangeControl(GameObject NewTarget)
    {
        if (Save != null)
        {
            Save.GetComponent<Hover>().Con = false;
            Save.GetComponent<Hover>().Status.SetActive(false);
        }
        Controlling = NewTarget;

        if (Controlling != null)
        {
            Controlling.GetComponent<Hover>().Con = true;
            Controlling.GetComponent<Hover>().Status.SetActive(true);
            Save = Controlling;
        }
    }
    public void DestroyDelaye(GameObject obj, int Time)
    {
        StartCoroutine(WaitDes(obj, Time));
    }
    public void SpawnDelaye(GameObject obj, int Time)
    {
        StartCoroutine(WaitSpawn(obj, Time));
    }
    IEnumerator WaitDes(GameObject obj, int Time)
    {
        yield return new WaitForSeconds(Time);
        Destroy(obj);
    }
    IEnumerator WaitSpawn(GameObject obj, int Time)
    {
        yield return new WaitForSeconds(Time);
        obj.SetActive(true);
    }



    public GameObject Nearest(GameObject obj, string Tag = "Player")
    {

        GameObject closestEnemy = null;
        float shortestDistance = float.MaxValue;
        GameObject[] item = GameObject.FindGameObjectsWithTag(Tag);
        foreach (GameObject element in item)
        {
            float distance = Vector3.Distance(element.transform.position, obj.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closestEnemy = element;
            }
        }
        return closestEnemy;
    }

    
}

    
