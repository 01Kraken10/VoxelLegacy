using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseStaff : MonoBehaviour
{
    public float TimeBetweenShoot;
    public float Timer;
    public ManaManager ManaBar;
    public float ManaCost;
    Animator anim;
    public int randomAnimIndex;
    public int AttackQuantity;
    private void Start()
    {
        anim = GetComponent<Animator>();
        randomAnimIndex = Random.Range(0, AttackQuantity);
        Timer = Time.time + TimeBetweenShoot;
    }
    void Update()
    {
        if(Input.GetMouseButton(0) && Time.time >= Timer)
        {
            ShootAnim();
            Timer = Time.time + TimeBetweenShoot;
        }
    }
    public void ShootAnim()
    {
        if (ManaBar.Mana >= ManaCost)
        {
            if (randomAnimIndex == 0)
            {
                anim.SetTrigger("ShootFirst");
            }
            else if (randomAnimIndex == 1)
            {
                anim.SetTrigger("ShootSecond");
            }
            else if (randomAnimIndex == 2)
            {
                anim.SetTrigger("ShootThird");
            }
            else if (randomAnimIndex == 3)
            {
                anim.SetTrigger("ShootFourth");
            }
            else if (randomAnimIndex == 4)
            {
                anim.SetTrigger("ShootFifth");
            }
            ManaBar.Mana -= ManaCost;
            randomAnimIndex = Random.Range(0, AttackQuantity);
        }
    }

    public void Dissolve()
    {
        gameObject.SetActive(false);
    }
}
