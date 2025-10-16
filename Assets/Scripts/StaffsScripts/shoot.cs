using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot : MonoBehaviour
{
    public GameObject bullet;
    public GameObject bulletpoz;
    void Shoot()
    {
        GameObject bulletObj = Instantiate(bullet, bulletpoz.transform.position, bulletpoz.transform.rotation);
        //bulletObj.transform.position = bullrtpoz.transform.position + bullrtpoz.transform.forward;
        //bulletObj.transform.forward = bullrtpoz.transform.forward;
    }
}
