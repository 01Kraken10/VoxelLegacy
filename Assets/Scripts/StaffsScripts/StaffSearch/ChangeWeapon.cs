using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeWeapon : MonoBehaviour
{
    [SerializeField]private GameObject[] Weapons;
    public SearchSlot[] SearchedStaffs;
    [SerializeField] private ParticleSystem ChangeEffect;
    public void Change(int StaffIndex)
    {
        for (int i = 0; i < Weapons.Length; i++)
        {
            if (i == StaffIndex)
            {
                ChangeEffect.Play();
                Weapons[i].SetActive(true);
                Weapons[i].GetComponent<Animator>().SetTrigger("Appear");
            }
            else
            {
                Weapons[i].GetComponent<Animator>().SetTrigger("Dissolve");
            }
        }
    }
    void LateUpdate()
    {
        for (int i = 0; i < 3; i++)
        {
            if(SearchedStaffs[i].transform.childCount > 0)
            {
                Weapons[i] = SearchedStaffs[i].child.gameObject.GetComponent<StaffIcon>().staff;
            }
        }
    }
}
