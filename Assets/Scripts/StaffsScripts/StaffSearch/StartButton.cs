using UnityEngine;

public class StartButton : MonoBehaviour
{
    public Transform First, Second, Third;
    [SerializeField] GameObject button;

    void Update()
    {
        bool isActive = First.childCount > 0 && Second.childCount > 0 && Third.childCount > 0;
        if (isActive)
        {
            button.SetActive(true);
        }else{
            button.SetActive(false);
        }
    }
}
