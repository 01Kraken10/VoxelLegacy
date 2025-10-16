using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform Target;
    public Vector3 Offset;
    void Start()
    {
        gameObject.GetComponent<Follow>().enabled = false;
        gameObject.GetComponent<Follow>().enabled = true;
    }
    private void LateUpdate()
    {
        transform.position = Target.position + Offset;
    }
}