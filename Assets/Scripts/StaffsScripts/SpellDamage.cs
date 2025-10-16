using UnityEngine;

public class SpellDamage : MonoBehaviour
{
    [SerializeField]private StatusEffectsData SpellEffect;

    public float Damage;
    public LayerMask CollisionLayer;
    public bool CollisionDestroy;
    private void OnCollisionEnter(Collision collision)
    {
        if (CollisionLayer == (CollisionLayer | (1 << collision.gameObject.layer)))
        {
            collision.gameObject.GetComponent<EnemyHpManager>().EnemyTakeDamage(Damage);
        }
        var effectable = collision.gameObject.GetComponent<IEffectable>();

        if (effectable != null)
        {
            effectable.ApplyEfect(SpellEffect);
        }

        Destroy(gameObject);
        
        if (CollisionDestroy)
        {
            Destroy(gameObject);
        }
    }
}
