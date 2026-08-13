using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LowHeath : MonoBehaviour
{
    // Start is called before the first frame update
    public int HpToActivate;
    private PlayerHealth playerHealth;
    public int Regeneration;
    public GameObject[] obj;
    public Text text;
    public string Text;
    public float Muti = 0.5f;
    

    private int OneTimeActive = 0;
    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHealth.Health < HpToActivate && OneTimeActive == 0)
        {
            OneTimeActive++;
            playerHealth.Health += Regeneration;
            playerHealth.muti = Muti;
            if(text != null)
                text.text = Text;

            if (obj != null)
            {
                foreach (var item in obj)
                {
                    item.SetActive(true);
                }
            }
        }
    }
}
