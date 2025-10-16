using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "StatusEffect")]
public class StatusEffectsData : ScriptableObject
{
    public string Name;
    public float dmgPerTick;
    public float TickTime;
    public float SlowingForce;
    public float LifeTime;

    public GameObject EffectParticles;
}
