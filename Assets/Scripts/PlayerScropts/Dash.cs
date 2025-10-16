using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Dash : MonoBehaviour
{
    public float DashForce;
    public float DashTime;
    public ParticleSystem particle;
    CharacterController controller;
    walk DashDirection;
    private void Start()
    {
        controller = GetComponent<CharacterController>();
        DashDirection = GetComponent<walk>();
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftShift)){
            Dashing();
        }
    }
    public void Dashing()
    {
        if (DashDirection.move != Vector3.zero)
        {
            StartCoroutine(DashCoroutine());
        }
    }
    private IEnumerator DashCoroutine()
    {
        particle.Play();
        float StartTime = Time.time;

        while (Time.time < StartTime + DashTime){
            controller.Move(DashDirection.move * DashForce * Time.deltaTime);
            yield return null;
        }
    }
}
