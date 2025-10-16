using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchSlot : MonoBehaviour
{
    public GameObject child;
    void Update()
    {
        if (gameObject.transform.childCount > 0)
        {
            child = transform.GetChild(0).gameObject;
        }
    }
}
