using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoints : MonoBehaviour
{
    public Transform Player;
    public int index;
    void Awake()
    {
       if(CheckpointsData.CheckpointIndex == index){
            Player.position = transform.position;
       } 
    }
    void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Player"){
            CheckpointsData.CheckpointIndex = index;
        }
    }
}
