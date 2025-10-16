using Unity.VisualScripting;
using UnityEngine;

public class DieZone : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerHP>().TakeDamage(999);
        }
    }
}
