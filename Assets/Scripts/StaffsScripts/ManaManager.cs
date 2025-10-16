using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaManager : MonoBehaviour
{
    public float Mana;
    [SerializeField] private float MaxMana;
    [SerializeField] private float ManaRegenSpeed;
    private float ManaRegenTimer = 0f;
    [SerializeField] private Image ManaImg;

    void Update()
    {
        ManaImg.fillAmount = Mana/MaxMana;

        if(Mana<MaxMana){
            if(Time.time >= ManaRegenTimer)
            {
                RegenMana(1f);
                ManaRegenTimer = Time.time + ManaRegenSpeed;
            }
        }
        else{
            ManaRegenTimer = Time.time + ManaRegenSpeed;
        }
    }
    public void RegenMana(float ManaRegenQuantity)
    {
        Mana += ManaRegenQuantity;
    }
}
