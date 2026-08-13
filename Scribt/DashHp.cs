using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DashHp : MonoBehaviour
{
    // Start is called before the first frame update

    public int MaxStamina = 100;
    public int Stamina;

    public Slider slider;
    public Text text;
    void Start()
    {
        Stamina = MaxStamina;
        if (slider != null)
        {
            slider.maxValue = MaxStamina;
            slider.value = Stamina;
        }
        if (text != null)
        {
            text.text = Stamina.ToString();
        }

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Dash()
    {
        Stamina--;
        if (slider != null)
            slider.value = Stamina;
        if (text != null) {
            text.text = Stamina.ToString();
        }
    }
    
}
