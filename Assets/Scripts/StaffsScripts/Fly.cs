using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fly : MonoBehaviour
{
    public float FlySpeed;
    public walk Player;
    public Transform FlyPoint, playerPos;
    public ParticleSystem ParticleSecond, ParticleFrist;
    public Animator WingAnim;
    public Rotate FlyBall;
    public ManaManager Mana;
    public float ManaCost;
    float timer;
    bool CanFly = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            timer = Time.time + ManaCost;
        }
        if (Input.GetMouseButton(0) && Mana.Mana > 0f)
        {
            if (Time.time >= timer)
            {
                Mana.Mana -= 1f;
                timer = Time.time + ManaCost;
            }
            CanFly = true;
            Player.CanMove = false;
            WingAnim.speed = 2.5f;
            FlyBall.RotateSpeed = 15;
        }
        if (Input.GetMouseButtonUp(0) || Mana.Mana <= 0f)
        {
            WingAnim.speed = 1f;
            FlyBall.RotateSpeed = 10;
            Player.CanMove = true;
            CanFly = false;
            Player.velocity = new Vector3(0, -4, 0);
        }
    }
    void FixedUpdate()
    {
        if (CanFly)
        {
            ParticleFrist.Play();
            ParticleSecond.Play();
            Vector3 dir = FlyPoint.position - playerPos.position;
            Player.velocity = dir * FlySpeed;
        }
    }
}
