using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GoogleMobileAds.Sample;

public class plane : MonoBehaviour
{
    float speed = 0.01f;
    public GameObject bullet;
    public GameObject rightside, leftside,main;
    int life = 5;
    public Slider ss;
    int levelno;
    public GameObject boss, sp;
    bool isboss;
    bool ispower;
    AudioSource aa;
    public Slider volume;
    bool isright, isleft;
    int mode;
    public GameObject lifeview;
    RewardedInterstitialAdController reward;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spwnbullet", 2f, 1f);
        levelno = PlayerPrefs.GetInt("levelno", 1);
        aa = GetComponent<AudioSource>();
        mode = PlayerPrefs.GetInt("mode", 1);
        lifeview.SetActive(false);
        reward = FindObjectOfType<RewardedInterstitialAdController>();
        reward.LoadAd();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.LeftArrow) || isleft)
        {
             var xpos = Mathf.Clamp(transform.position.x - speed, -2.15f, 2.15f);
             transform.position = new Vector2(xpos, transform.position.y);
        }
        if (Input.GetKey(KeyCode.RightArrow) || isright)
        {
            var xpos = Mathf.Clamp(transform.position.x + speed, -2.15f, 2.15f);
            transform.position = new Vector2(xpos, transform.position.y);
        }
        if(mode == 2)
        {
            touch();
        }
        if(mode == 3)
        {
            accslaration();
        }
        win();
    }

    void touch()
    {
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            Vector2 tpos = t.position;
            float half = Screen.width / 2;
            if(tpos.x < half)
            {
                isleft=true;
            }
            else
            {
                isright=true;
            }
        }
        else
        {
            isright = false;
            isleft = false;
        }
    }

    void accslaration()
    {
        if (Input.acceleration.x < -0.1f)
        {
            isleft=true;
        }
        else if (Input.acceleration.x > 0.1f)
        {
            isright = true;
        }
        else
        {
            isright = false;
            isleft = false;
        }
    }
    void spwnbullet()
    {
        Instantiate(bullet,rightside.transform.position,Quaternion.identity);
        Instantiate(bullet, leftside.transform.position, Quaternion.identity);
        aa.Play();
        if (ispower)
        {
            Instantiate(bullet, main.transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemybullet")
        {
            life--;
            ss.value = life;
            Destroy(collision.gameObject);
            if (life == 0)
            {
                lifeview.SetActive(true);
               // Destroy(this.gameObject);
                
            }

        }

        if(collision.gameObject.tag == "power")
        {
            ispower = true;
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "health")
        {
            life ++;
            ss.value = life;
            Destroy(collision.gameObject);
        }
    }
    void win()
    {
        if((levelno == 3|| levelno == 5) )
        {
            GameObject[] t = GameObject.FindGameObjectsWithTag("enemy");
            int j = t.Length;
            if (j == 0 && isboss==false)
            {
                isboss = true;
                Instantiate(boss,sp.transform.position, Quaternion.identity);
            }
        }
        else
        {
            GameObject[] s = GameObject.FindGameObjectsWithTag("enemy");
            int k = s.Length;
            if (k == 0)
            {
                SceneManager.LoadScene("win");
            }
        }
        
    }

    public void onvolume()
    {
        float vol = volume.value;
        aa.volume = vol;
    }

    public void onlifebtnclick()
    {
        reward.ShowAd();
        lifeview.SetActive(false);
        life = 5;
        ss.value = life;

    }

    public void nobtnclick()
    {
        SceneManager.LoadScene("loss");
    }
}
