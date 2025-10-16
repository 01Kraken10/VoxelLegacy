using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] float Hp;
    [SerializeField] float MaxHp;
    [SerializeField] GameObject RestartUI;
    public Image PlayerHpBar;
    public void TakeDamage(float dmg){
        Hp-=dmg;
        PlayerHpBar.fillAmount = Hp / MaxHp;
        if (Hp <= 0){
            RestartUI.SetActive(true);
            SceneManager.LoadScene(0);
        }
    }
}