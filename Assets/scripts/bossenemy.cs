using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class bossenemy : MonoBehaviour
{
    public GameObject bossenemybullet, right, left;
    int boss;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spwnenemybullet", 2f, 2f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void spwnenemybullet()
    {
        Instantiate(bossenemybullet, right.transform.position, Quaternion.identity);
        Instantiate(bossenemybullet, left.transform.position, Quaternion.identity);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "bullet")
        {
            boss++;
            Destroy(collision.gameObject);
            if (boss == 20)
            {
                boss = 0;
                Destroy(this.gameObject);
                SceneManager.LoadScene("win");
            }
        }
    }
}
