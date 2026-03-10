using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropRobot : MonoBehaviour
{
    public GameObject prefab;

    public float starttime;
    void Start()
    {
        InvokeRepeating("SpawnObject", starttime, 10f);
    }

    void SpawnObject()
    {
        Instantiate(prefab, transform.position, Quaternion.identity);
    }
}
