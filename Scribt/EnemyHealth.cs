
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealth : MonoBehaviour


{
    // Start is called before the first frame update

    public float MaxHeath = 100;
    private float Health;
    public GameObject NormalHitEffect;
    public GameObject HealEffect;
    public Slider slider;
    public GameObject SoulPrefabe;
    public Text text;

    private DashHp dashHp;
    private TakeDmgRenderer takeDmgRenderer;
    public string TypeThis = "";
    void Start()
    {
        takeDmgRenderer = GetComponent<TakeDmgRenderer>();
        Health = MaxHeath;
        dashHp = GetComponent<DashHp>();
        if(text!=null)
        text.text = Health.ToString();
        if(slider!=null)
        slider.maxValue = Health;
    }

    // Update is called once per frame
    void Update()
    {
        if(text!=null)
        text.text = Health.ToString();
        if(slider!=null)
        slider.value = Health;
    }
    public void TakeDMG(float damage)
    {
        if (dashHp != null && dashHp.Stamina > 0)
        {
            dashHp.Dash();
            return;
        }
        Health -= damage;
        takeDmgRenderer.TakeDmgRender();

        Instantiate(NormalHitEffect, transform.position, Quaternion.identity);
        if (Health <= 0)
        {
            if (SoulPrefabe != null)
            {
                GameObject soul = Instantiate(SoulPrefabe, transform.position, Quaternion.identity);
                soul.GetComponent<Soul>().Type = TypeThis;
            }

            Destroy(this.gameObject);
        }
    }

    public void Heal(float heal)
    {
        Health += heal;
        if (Health > MaxHeath)
        {
            Health = MaxHeath;
        }
       
        
        Instantiate(HealEffect, transform.position, Quaternion.identity);
        
    }
}
