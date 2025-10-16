using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildStaff : MonoBehaviour
{
    [SerializeField] GameObject[] Cubes;
    [SerializeField] GameObject CubesParent, AllCubes;
    [SerializeField] GameObject[] TransparentCubes;
    [SerializeField] int CubeIndex;
    public void ChandeIndex(){
        TransparentCubes[CubeIndex].SetActive(false);
        CubeIndex++;
        if(CubeIndex >= 3){
            CubeIndex = 0;
        }
        TransparentCubes[CubeIndex].SetActive(true);
    }
    public void Build(){
        GameObject SpawnedCube = Instantiate(Cubes[CubeIndex], CubesParent.transform);
        SpawnedCube.transform.parent = null;
    }
    public void OnDisable()
    {
        AllCubes.SetActive(false);
    }
    public void OnEnable()
    {
        AllCubes.SetActive(true);
    }
}
