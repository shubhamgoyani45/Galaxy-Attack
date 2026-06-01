using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject spwnpoint;
    public GameObject enemybullet;
    public GameObject[] powers;
    int r;
    // Start is called before the first frame update
    void Start()
    {
        r = Random.Range(2,20);
        InvokeRepeating("spwnenemybullet",3f,3f);
        InvokeRepeating("spwnpower", r, r);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void spwnenemybullet()
    {
        Instantiate(enemybullet,spwnpoint.transform.position,Quaternion.identity);
    }

    void spwnpower()
    {
        int s = Random.Range(0, 2);
        Instantiate(powers[s], spwnpoint.transform.position, Quaternion.identity);
    }
}
