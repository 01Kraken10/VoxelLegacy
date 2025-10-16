using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DropSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if(transform.childCount == 0){
            GameObject dropped = eventData.pointerDrag;
            StaffIcon Icon = dropped.GetComponent<StaffIcon>();
            Icon.ParentObject = transform;
        }
    }
}
