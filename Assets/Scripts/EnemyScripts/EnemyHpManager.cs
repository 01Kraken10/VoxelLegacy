using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHpManager : MonoBehaviour, IEffectable
{
    [SerializeField]private StatusEffectsData CurrentEffect;

    public float EnemyMaxHp;
    public float EnemyCurrentHp;
    void Update()
    {
        EnemyCurrentHp = Mathf.Clamp(EnemyCurrentHp, 0, EnemyMaxHp);

        if (CurrentEffect != null)  HandleEffect();
    }

    public void EnemyTakeDamage(float takenDamage){
        EnemyCurrentHp -= takenDamage;
    }

    public void ApplyEfect(StatusEffectsData _data){
        CurrentEffect = _data;
        Instantiate(_data.EffectParticles, transform.position, Quaternion.identity);
    }
    
    public void RemoveEffect(){
        CurrentEffect = null;
    }

    private float CurreftEffectTime = 0f;
    private float LastTickTime = 0f;
    public void HandleEffect(){
        CurreftEffectTime += Time.deltaTime;

        if (CurreftEffectTime >= CurrentEffect.LifeTime)    RemoveEffect();

        if (CurrentEffect.dmgPerTick != 0f && CurreftEffectTime > LastTickTime + CurrentEffect.TickTime)
        {
            LastTickTime = CurreftEffectTime;
            EnemyCurrentHp -= CurrentEffect.dmgPerTick;
        }
    }
}
