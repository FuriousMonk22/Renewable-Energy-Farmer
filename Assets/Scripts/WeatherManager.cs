using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class WeatherManager : MonoBehaviour
{
    public float gameTime;
    public GameObject sun;
    public GameObject moon;
    public GameObject nightSky;
    public GameObject daySky;
    public GameObject dayPlane1;
    public GameObject dayPlane2;
    public GameObject dayPlane3;
    public GameObject nightPlane1;
    public GameObject nightPlane2;
    public GameObject nightPlane3;
    public GameObject dayBuildings;
    public GameObject nightBuildings;
    public GameObject clockHand;
    public GameObject clockHand2;
    public GameObject dayLightPoles;
    public GameObject nightLightPoles;
    public GameObject stars;
    public GameObject startposobj;
    public Vector3 StartPosition;
    public GameObject endposobj;
    private Transform target;
    public GameObject globalVolume;
    public GameObject lights;
    public GameObject popupLight1;
    public GameObject popupLight2;
    public GameObject popupLight3;
    public AudioSource clearDaySound;
    public AudioSource clearNightSound;
    public AudioSource windySound;
    public AudioSource rainySound;
    public Volume ppv;

    public TMP_Text weatherText;
    public GameObject sunnyWeather;
    public GameObject cloudyWeather;
    public GameObject windyWeather;
    public GameObject rainyWeather;

    public TMP_Text weatherText2;
    public GameObject sunnyWeather2;
    public GameObject cloudyWeather2;
    public GameObject windyWeather2;
    public GameObject rainyWeather2;

    public GameObject cloudyClouds;

    public ParticleSystem rainParticles;

    //public int gameHour;
    public TMP_Text gameTimeText;

    public float RadNum = 0f;
    public float RadNum2 = 0f;
    public int ok;
    int isDay;
    //int isNight;

    void Start()
    {
        //target = endposobj.GetComponent<Transform>();
        isDay = 1;
        //isNight = 0;
        gameTime = 7;
        gameTimeText.text = (int)gameTime + ":00";
        StartPosition = sun.transform.position;
        if (PlayerPrefs.GetFloat("RadNum2") != 0)
            RadNum = PlayerPrefs.GetFloat("RadNum2");
        else
            RadNum = Random.Range(1, 5);
        RadNum2 = Random.Range(1, 5);
        PlayerPrefs.SetFloat("RadNum2", RadNum2);
        if (RadNum == 3)
        {
            windySound.Play();
            rainySound.Stop();
            //rainParticles.Stop();
        }
        if (RadNum == 4)
        {
            windySound.Stop();
            rainySound.Play();
            rainParticles.Play();
        }
        Debug.Log(RadNum);
        Debug.Log(RadNum2);
        ppv = globalVolume.GetComponent<Volume>();

        //today
        if(RadNum == 1 || RadNum == 5)
        {
            sunnyWeather.SetActive(true);
            rainyWeather.SetActive(false);
            cloudyWeather.SetActive(false);
            windyWeather.SetActive(false);
            cloudyClouds.SetActive(false);
            //windySound.Stop();
            //rainySound.Stop();
            weatherText.text = "Today: sunny!";
            //ok = 2;
        }

        if (RadNum == 2)
        {
            sunnyWeather.SetActive(false);
            rainyWeather.SetActive(false);
            cloudyWeather.SetActive(true);
            windyWeather.SetActive(false);
            cloudyClouds.SetActive(true);
            //windySound.Stop();
            //rainySound.Stop();
            weatherText.text = "Today: cloudy!";
            //ok = 2;
        }

        if (RadNum == 3)
        {
            sunnyWeather.SetActive(false);
            rainyWeather.SetActive(false);
            cloudyWeather.SetActive(false);
            windyWeather.SetActive(true);
            cloudyClouds.SetActive(false);
            //windySound.Play();
            //rainySound.Stop();
            weatherText.text = "Today: windy!";
            //ok = 2;
        }

        if (RadNum == 4)
        {
            sunnyWeather.SetActive(false);
            rainyWeather.SetActive(true);
            cloudyWeather.SetActive(false);
            windyWeather.SetActive(false);
            cloudyClouds.SetActive(true);
            //windySound.Stop();
            //rainySound.Play();
            weatherText.text = "Today: rainy!";
            //ok = 2;
        }

        //tomorrow
        if (RadNum2 == 1 || RadNum2 == 5)
        {
            sunnyWeather2.SetActive(true);
            rainyWeather2.SetActive(false);
            cloudyWeather2.SetActive(false);
            windyWeather2.SetActive(false);
            //windySound.Stop();
            //rainySound.Stop();
            weatherText2.text = "Tomorrow: sunny!";
            //ok = 2;
        }

        if (RadNum2 == 2)
        {
            sunnyWeather2.SetActive(false);
            rainyWeather2.SetActive(false);
            cloudyWeather2.SetActive(true);
            windyWeather2.SetActive(false);
            //windySound.Stop();
            //rainySound.Stop();
            weatherText2.text = "Tomorrow: cloudy!";
            //ok = 2;
        }

        if (RadNum2 == 3)
        {
            sunnyWeather2.SetActive(false);
            rainyWeather2.SetActive(false);
            cloudyWeather2.SetActive(false);
            windyWeather2.SetActive(true);
            //windySound.Play();
            //rainySound.Stop();
            weatherText2.text = "Tomorrow: windy!";
            //ok = 2;
        }

        if (RadNum2 == 4)
        {
            sunnyWeather2.SetActive(false);
            rainyWeather2.SetActive(true);
            cloudyWeather2.SetActive(false);
            windyWeather2.SetActive(false);
            //windySound.Stop();
            //rainySound.Play();
            weatherText2.text = "Tomorrow: rainy!";
            //ok = 2;
        }
    }

    void Update()
    {
        //ppv.weight = (Mathf.Round(gameTime * 100f) / 100f) % 100f;
        //ppv.weight = (Mathf.Round(gameTime * 100f) % 100f) / 100;

        if (gameTime >= 18 && gameTime < 18.99)
        {
            ppv.weight = (Mathf.Round(gameTime * 100f) % 100f) / 100;
            if (gameTime >= 18.25)
            {
                stars.SetActive(true);
                if (isDay == 1)
                {
                    isDay = 0;
                    //isNight = 1;
                    clearDaySound.Stop();
                    clearNightSound.Play();
                }
            }
            if (gameTime >= 18.75)
            {
                //stars.SetActive(true);
                dayPlane1.SetActive(false);
                dayPlane2.SetActive(false);
                dayPlane3.SetActive(false);
                nightPlane1.SetActive(true);
                nightPlane2.SetActive(true);
                nightPlane3.SetActive(true);
                nightBuildings.SetActive(true);
                dayBuildings.SetActive(false);
                dayLightPoles.SetActive(false);
                nightLightPoles.SetActive(true);
                lights.SetActive(true);
                popupLight1.SetActive(true);
                popupLight2.SetActive(true);
                popupLight3.SetActive(true);
            }
        }

        if (gameTime >= 6 && gameTime < 6.99)
        {
            ppv.weight = 1- (Mathf.Round(gameTime * 100f) % 100f) / 100;
            if (gameTime >= 6.25)
            {
                //stars.SetActive(false);
                dayPlane1.SetActive(true);
                dayPlane2.SetActive(true);
                dayPlane3.SetActive(true);
                nightPlane1.SetActive(false);
                nightPlane2.SetActive(false);
                nightPlane3.SetActive(false);
                dayBuildings.SetActive(true);
                nightBuildings.SetActive(false);
                dayLightPoles.SetActive(true);
                nightLightPoles.SetActive(false);
                lights.SetActive(false);
                popupLight1.SetActive(false);
                popupLight2.SetActive(false);
                popupLight3.SetActive(false);
            }
            if (gameTime >= 6.75)
            {
                stars.SetActive(false);
                if (isDay == 0)
                {
                    isDay = 1;
                    //isNight = 0;
                    clearDaySound.Play();
                    clearNightSound.Stop();
                }
            }
        }
        // 1 - sunny
        // 2 - cloudy
        // 3 - windy
        // 4 - rainy
        PlayerPrefs.SetFloat("RandomWeather", RadNum);
        PlayerPrefs.SetFloat("RadNum2", RadNum2);
        gameTime += 0.4f * Time.deltaTime;
        PlayerPrefs.SetFloat("TotalTime", gameTime);
        gameTimeText.text = (int)gameTime + ":00";
        if (gameTime > 24)
            gameTime = 0;
        if (gameTime > 19 || gameTime < 7)
        {
            // NIGHT TIME
            //moon.transform.position = Vector2.MoveTowards(moon.transform.position, target.position, 0.2f);
            //if (ok == 2)
            //{
            //    moon.transform.
            //}
            moon.transform.Translate(Vector3.left * 7.8f * Time.deltaTime);
            StartPosition = startposobj.transform.position;
            sun.transform.position = StartPosition;
            sun.SetActive(false);
            moon.SetActive(true);
            //nightSky.SetActive(true);
            //daySky.SetActive(false);
            /*
            stars.SetActive(true);
            dayPlane1.SetActive(false);
            dayPlane2.SetActive(false);
            dayPlane3.SetActive(false);
            nightPlane1.SetActive(true);
            nightPlane2.SetActive(true);
            nightPlane3.SetActive(true);
            nightBuildings.SetActive(true);
            dayBuildings.SetActive(false);
            dayLightPoles.SetActive(false);
            nightLightPoles.SetActive(true);
            lights.SetActive(true);
            popupLight1.SetActive(true);
            popupLight2.SetActive(true);
            popupLight3.SetActive(true);
            */
            //grass.GetComponent<Image>().color = new Color32(110, 110, 110, 225);
            clockHand.transform.Rotate(0, 0, -12f * Time.deltaTime);
            clockHand2.transform.Rotate(0, 0, -12f * Time.deltaTime);

            //ppv.weight = 1f;

            //LeanTween.moveY(sun, 39.3f, 0.001f);
            //LeanTween.moveY(moon, 39.3f, 0.001f);
            ok = 1;
        }
        else
        {
            if (ok == 1)
            {
                RadNum = RadNum2;
                RadNum2 = Random.Range(1, 5);
                ok = 2;
                Debug.Log(RadNum);
                Debug.Log(RadNum2);
                if (RadNum == 3)
                {
                    windySound.Play();
                    rainySound.Stop();
                    rainParticles.Stop();
                }
                if (RadNum == 4)
                {
                    windySound.Stop();
                    rainySound.Play();
                    rainParticles.Play();
                }
            }

            //today
            if (RadNum == 1 || RadNum == 5)
            {
                sunnyWeather.SetActive(true);
                rainyWeather.SetActive(false);
                cloudyWeather.SetActive(false);
                windyWeather.SetActive(false);
                cloudyClouds.SetActive(false);
                weatherText.text = "Today: sunny!";
                rainParticles.Stop();
                //windySound.Stop();
                //rainySound.Stop();
            }

            if (RadNum == 2)
            {
                sunnyWeather.SetActive(false);
                rainyWeather.SetActive(false);
                cloudyWeather.SetActive(true);
                windyWeather.SetActive(false);
                cloudyClouds.SetActive(true);
                weatherText.text = "Today: cloudy!";
                rainParticles.Stop();
                //windySound.Stop();
                //rainySound.Stop();
            }

            if (RadNum == 3)
            {
                sunnyWeather.SetActive(false);
                rainyWeather.SetActive(false);
                cloudyWeather.SetActive(false);
                windyWeather.SetActive(true);
                cloudyClouds.SetActive(false);
                weatherText.text = "Today: windy!";
                rainParticles.Stop();
                //windySound.Play();
                //rainySound.Stop();
            }

            if (RadNum == 4)
            {
                sunnyWeather.SetActive(false);
                rainyWeather.SetActive(true);
                cloudyWeather.SetActive(false);
                windyWeather.SetActive(false);
                cloudyClouds.SetActive(true);
                weatherText.text = "Today: rainy!";
                //windySound.Stop();
                //rainySound.Play();
            }

            //tomorrow
            if (RadNum2 == 1 || RadNum2 == 5)
            {
                sunnyWeather2.SetActive(true);
                rainyWeather2.SetActive(false);
                cloudyWeather2.SetActive(false);
                windyWeather2.SetActive(false);
                weatherText2.text = "Tomorrow: sunny!";
                //windySound.Stop();
                //rainySound.Stop();
            }

            if (RadNum2 == 2)
            {
                sunnyWeather2.SetActive(false);
                rainyWeather2.SetActive(false);
                cloudyWeather2.SetActive(true);
                windyWeather2.SetActive(false);
                weatherText2.text = "Tomorrow: cloudy!";
                //windySound.Stop();
                //rainySound.Stop();
            }

            if (RadNum2 == 3)
            {
                sunnyWeather2.SetActive(false);
                rainyWeather2.SetActive(false);
                cloudyWeather2.SetActive(false);
                windyWeather2.SetActive(true);
                weatherText2.text = "Tomorrow: windy!";
                //windySound.Play();
                //rainySound.Stop();
            }

            if (RadNum2 == 4)
            {
                sunnyWeather2.SetActive(false);
                rainyWeather2.SetActive(true);
                cloudyWeather2.SetActive(false);
                windyWeather2.SetActive(false);
                weatherText2.text = "Tomorrow: rainy!";
                //windySound.Stop();
                //rainySound.Play();
            }

            // DAY TIME
            //sun.transform.position = Vector2.MoveTowards(sun.transform.position, target.position, 0.2f);
            sun.transform.Translate(Vector3.left * 7.8f * Time.deltaTime);
            StartPosition = startposobj.transform.position;
            moon.transform.position = StartPosition;
            sun.SetActive(true);
            moon.SetActive(false);
            //nightSky.SetActive(false);
            //daySky.SetActive(true);
            /*
            stars.SetActive(false);
            dayPlane1.SetActive(true);
            dayPlane2.SetActive(true);
            dayPlane3.SetActive(true);
            nightPlane1.SetActive(false);
            nightPlane2.SetActive(false);
            nightPlane3.SetActive(false);
            dayBuildings.SetActive(true);
            nightBuildings.SetActive(false);
            dayLightPoles.SetActive(true);
            nightLightPoles.SetActive(false);
            lights.SetActive(false);
            popupLight1.SetActive(false);
            popupLight2.SetActive(false);
            popupLight3.SetActive(false);
            */
            //grass.GetComponent<Image>().color = new Color32(255, 255, 225, 225);
            clockHand.transform.Rotate(0, 0, -12f * Time.deltaTime);
            clockHand2.transform.Rotate(0, 0, -12f * Time.deltaTime);

            //ppv.weight = 0f;

            //LeanTween.moveY(sun, 39.3f, 0.001f);
            //LeanTween.moveY(moon, 39.3f, 0.001f);
        }
    }
}
