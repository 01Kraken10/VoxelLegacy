using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControllere : MonoBehaviour
{
    public void Change(int scene)
    {
        SceneManager.LoadScene(scene);
    }
}
