using UnityEngine;

public class ChangeStaff : MonoBehaviour
{
    public int SearchedStaff;
    public GameObject[] Staffs;
    public ParticleSystem ChangeEffect;
    void Update()
    {
        if(!Input.GetMouseButton(0)){
            int PreviousStaff = SearchedStaff;

            if(Input.GetAxis("Mouse ScrollWheel") > 0f){
                if(SearchedStaff >= Staffs.Length - 1){
                    SearchedStaff = 0;
                }else{
                    SearchedStaff++;
                }
            }
            if (Input.GetAxis("Mouse ScrollWheel") < 0f)
            {
                if (SearchedStaff <= 0)
                {
                    SearchedStaff = Staffs.Length - 1;
                }
                else
                {
                    SearchedStaff--;
                }
            }

            if(PreviousStaff != SearchedStaff){
                SelectStaff(SearchedStaff);
            }
        }
    }
    void SelectStaff(int SearchedIndex){
        foreach (GameObject item in Staffs)
        {
            item.SetActive(false);
        }
        ChangeEffect.Play();
        Staffs[SearchedIndex].SetActive(true);
        Staffs[SearchedIndex].GetComponent<Animator>().SetTrigger("Appear");
    }
}
