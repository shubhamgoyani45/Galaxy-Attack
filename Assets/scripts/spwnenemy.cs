using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class spwnenemy : MonoBehaviour
{
    public GameObject[] enemyes;
    int levelno;
    // Start is called before the first frame update
    void Start()
    {
        levelno = PlayerPrefs.GetInt("levelno", 1);
        Instantiate(enemyes[levelno-1], transform.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
