// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.Rendering;
// using UnityEngine.Rendering.Universal;
// public class Pause : MonoBehaviour
// {
//     [SerializeField] GameObject PauseUI;
//     public Volume Volume;
//     private ColorAdjustments colorAdjustments;
//     private void Start()
//     {
//         Volume.profile.TryGet<ColorAdjustments>(out colorAdjustments);
//     }
//     public void OnPause()
//     {
//         Time.timeScale = 0f;
//         PauseUI.SetActive(true);
//         colorAdjustments.saturation.value = Mathf.Clamp(-100f, -100f, -100f);
//     }
//     public void UnPause()
//     {
//         Time.timeScale = 1f;
//         PauseUI.SetActive(false);
//         colorAdjustments.saturation.value = Mathf.Clamp(100f, 100f, 100f);
//     }

//     public void DiePause()
//     {
//         colorAdjustments.saturation.value = Mathf.Clamp(-100f, -100f, -100f);
//         Time.timeScale = 0f;
//     }
// }
