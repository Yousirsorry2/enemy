using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float Health = 1000;
    public GameObject NormalHitEffect;
    public GameObject HealEffect;
    public GameObject gameover;
    public Slider mainhp;
    public Text hptext;
    public Slider slider;

    private float maxhp;

    public float muti = 1;

    private TakeDmgRenderer takeDmgRenderer;
    void Start()
    {

        maxhp = Health;

        if (gameover != null)
            gameover.SetActive(false);

        if (mainhp != null)
            mainhp.maxValue = maxhp;

        if (slider != null)
            slider.maxValue = maxhp;

        takeDmgRenderer = GetComponent<TakeDmgRenderer>();
    }

    void Update()
    {
        // Update UI
        if (hptext != null)
            hptext.text = Mathf.CeilToInt(Health).ToString() + " / " + Mathf.CeilToInt(maxhp).ToString();

        if (mainhp != null)
            mainhp.value = Health;

        if (slider != null)
            slider.value = Health;
    }

    public void TakeDMG(float damage)
    {
        Health = Health - (damage * muti);
        takeDmgRenderer.TakeDmgRender();
        Instantiate(NormalHitEffect, transform.position, Quaternion.identity);

        if (Health <= 0)
        {
            Health = 0;
            
            if (gameover != null)
                gameover.SetActive(true);
            Destroy(this.gameObject);
        }
    }

    public void Heal(float heal)
    {
        Health += heal;
        Health = Mathf.Min(Health, maxhp); // ไม่ให้เกิน maxhp
        Instantiate(HealEffect, transform.position, Quaternion.identity);
    }
}
