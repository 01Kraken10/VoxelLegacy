using UnityEngine;

public class MagicInput : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<SpellElement>() != null){
            
        }
    }
}
