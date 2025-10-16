using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SearchedIcons : MonoBehaviour
{
    public SearchSlot Img;
    void LateUpdate()
    {
        if(Img.transform.childCount > 0)
        {
            GetComponent<Image>().sprite = Img.child.gameObject.GetComponent<StaffIcon>().image.sprite;
        }
    }
}