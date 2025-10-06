using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Collectables : MonoBehaviour
{
    public float totalEnergy;

    public float totalDollars;

    public float airEnergy;
    public float airEnergy1;
    public float airEnergy2;
    public float airEnergy3;
    public float airEnergy4;
    public float airEnergy5;
    public float airEnergy6;
    public float airEnergy7;
    public float airEnergy8;
    public float airEnergy9;

    public float solarEnergy;
    public float solarEnergy1;
    public float solarEnergy2;
    public float solarEnergy3;
    public float solarEnergy4;
    public float solarEnergy5;
    public float solarEnergy6;
    public float solarEnergy7;
    public float solarEnergy8;
    public float solarEnergy9;

    public float hydroEnergy1;
    public float hydroEnergy2;
    public float hydroEnergy3;
    public float hydroEnergy4;

    public float gameTime;

    public float hydroEnergyAmount;
    public float solarEnergyAmount;
    public float airEnergyAmount;

    public GameObject maxHydro;
    public GameObject maxSolar;
    public GameObject maxWind;

    public TMP_Text energyText;
    public TMP_Text dollarText;
    public GameObject notEnough;
    public TMP_Text Resources;

    public Button collectAllSolar;

    public GameObject windTurbine1;
    public GameObject windTurbine2;
    public GameObject windTurbine3;
    public GameObject windTurbine4;
    public GameObject windTurbine5;
    public GameObject windTurbine6;
    public GameObject windTurbine7;
    public GameObject windTurbine8;
    public GameObject windTurbine9;
    public GameObject windTurbine10;

    public GameObject windTurbineYes1;
    public GameObject windTurbineYes2;
    public GameObject windTurbineYes3;
    public GameObject windTurbineYes4;
    public GameObject windTurbineYes5;
    public GameObject windTurbineYes6;
    public GameObject windTurbineYes7;
    public GameObject windTurbineYes8;
    public GameObject windTurbineYes9;
    public GameObject windTurbineYes10;

    public GameObject solar2;
    public GameObject solar3;
    public GameObject solar4;
    public GameObject solar5;
    public GameObject solar6;
    public GameObject solar7;
    public GameObject solar8;
    public GameObject solar9;
    public GameObject solar10;

    public GameObject solarYes2;
    public GameObject solarYes3;
    public GameObject solarYes4;
    public GameObject solarYes5;
    public GameObject solarYes6;
    public GameObject solarYes7;
    public GameObject solarYes8;
    public GameObject solarYes9;
    public GameObject solarYes10;

    public GameObject hydro1;
    public GameObject hydro2;
    public GameObject hydro3;
    public GameObject hydro4;

    public GameObject hydroYes1;
    public GameObject hydroYes2;
    public GameObject hydroYes3;
    public GameObject hydroYes4;

    void Start()
    {
        totalEnergy = PlayerPrefs.GetFloat("TotalEnergy");
        totalDollars = PlayerPrefs.GetFloat("TotalDollars");
        energyText.text = (int)totalEnergy + "";
        dollarText.text = (int)totalDollars + "";

        airEnergy = PlayerPrefs.GetFloat("AirEnergy");
        airEnergy1 = PlayerPrefs.GetFloat("AirEnergy1");
        airEnergy2 = PlayerPrefs.GetFloat("AirEnergy2");
        airEnergy3 = PlayerPrefs.GetFloat("AirEnergy3");
        airEnergy4 = PlayerPrefs.GetFloat("AirEnergy4");
        airEnergy5 = PlayerPrefs.GetFloat("AirEnergy5");
        airEnergy6 = PlayerPrefs.GetFloat("AirEnergy6");
        airEnergy7 = PlayerPrefs.GetFloat("AirEnergy7");
        airEnergy8 = PlayerPrefs.GetFloat("AirEnergy8");
        airEnergy9 = PlayerPrefs.GetFloat("AirEnergy9");

        solarEnergy = PlayerPrefs.GetFloat("SolarEnergy");
        solarEnergy1 = PlayerPrefs.GetFloat("SolarEnergy1");
        solarEnergy2 = PlayerPrefs.GetFloat("SolarEnergy2");
        solarEnergy3 = PlayerPrefs.GetFloat("SolarEnergy3");
        solarEnergy4 = PlayerPrefs.GetFloat("SolarEnergy4");
        solarEnergy5 = PlayerPrefs.GetFloat("SolarEnergy5");
        solarEnergy6 = PlayerPrefs.GetFloat("SolarEnergy6");
        solarEnergy7 = PlayerPrefs.GetFloat("SolarEnergy7");
        solarEnergy8 = PlayerPrefs.GetFloat("SolarEnergy8");
        solarEnergy9 = PlayerPrefs.GetFloat("SolarEnergy9");

        hydroEnergy1 = PlayerPrefs.GetFloat("HydroEnergy1");
        hydroEnergy2 = PlayerPrefs.GetFloat("HydroEnergy2");
        hydroEnergy3 = PlayerPrefs.GetFloat("HydroEnergy3");
        hydroEnergy4 = PlayerPrefs.GetFloat("HydroEnergy4");

        //shop wind 
        if (PlayerPrefs.GetInt("1WindTurbine") == 1)
        {
            windTurbine1.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(true);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine1.SetActive(false);
        }

        if (PlayerPrefs.GetInt("2WindTurbine") == 1)
        {
            windTurbine2.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(true);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine2.SetActive(false);
        }

        if (PlayerPrefs.GetInt("3WindTurbine") == 1)
        {
            windTurbine3.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(true);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine3.SetActive(false);
        }

        if (PlayerPrefs.GetInt("4WindTurbine") == 1)
        {
            windTurbine4.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(true);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine4.SetActive(false);
        }

        if (PlayerPrefs.GetInt("5WindTurbine") == 1) 
        {
            windTurbine5.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(true);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine5.SetActive(false);
        }

        if (PlayerPrefs.GetInt("6WindTurbine") == 1) 
        {
            windTurbine6.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(true);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine6.SetActive(false);
        }

        if (PlayerPrefs.GetInt("7WindTurbine") == 1)
        {
            windTurbine7.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(true);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine7.SetActive(false);
        }

        if (PlayerPrefs.GetInt("8WindTurbine") == 1)
        {
            windTurbine8.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(true);
            windTurbineYes10.SetActive(false);
        }
        else
        {
            windTurbine8.SetActive(false);
        }

        if (PlayerPrefs.GetInt("9WindTurbine") == 1)
        {
            windTurbine9.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(true);
        }
        else
        {
            windTurbine9.SetActive(false);
        }
        //modif
        if (PlayerPrefs.GetInt("10WindTurbine") == 1)
        {
            windTurbine10.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            maxWind.SetActive(true);
        }
        else
        {
            windTurbine10.SetActive(false);
        }

        //shop solar
        if (PlayerPrefs.GetInt("2Solar") == 1)
        {
            solar2.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(true);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar2.SetActive(false);
        }

        if (PlayerPrefs.GetInt("3Solar") == 1)
        {
            solar3.SetActive(true);
            solarYes2.SetActive(false); 
            solarYes3.SetActive(false);
            solarYes4.SetActive(true);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar3.SetActive(false);
        }

        if (PlayerPrefs.GetInt("4Solar") == 1)
        {
            solar4.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(true);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar4.SetActive(false);
        }

        if (PlayerPrefs.GetInt("5Solar") == 1)
        {
            solar5.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(true);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar5.SetActive(false);
        }

        if (PlayerPrefs.GetInt("6Solar") == 1)
        {
            solar6.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(true);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar6.SetActive(false);
        }

        if (PlayerPrefs.GetInt("7Solar") == 1)
        {
            solar7.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(true);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
        }
        else
        {
            solar7.SetActive(false);
        }

        if (PlayerPrefs.GetInt("8Solar") == 1) 
        {
            solar8.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(true);
            solarYes10.SetActive(false);
        }
        else
        {
            solar8.SetActive(false);
        }

        if (PlayerPrefs.GetInt("9Solar") == 1)
        {
            solar9.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(true);
        }
        else
        {
            solar9.SetActive(false);
        }
        //modif
        if (PlayerPrefs.GetInt("10Solar") == 1)
        {
            solar10.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            maxSolar.SetActive(true);
        }
        else
        {
            solar10.SetActive(false);
        }

        //shop hydro
        if (PlayerPrefs.GetInt("1Hydro") == 1)
        {
            hydro1.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(true);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(false);
        }
        else
        {
            hydro1.SetActive(false);
        }

        if (PlayerPrefs.GetInt("2Hydro") == 1) 
        {
            hydro2.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(true);
            hydroYes4.SetActive(false);
        }
        else
        {
            hydro2.SetActive(false);
        }

        if (PlayerPrefs.GetInt("3Hydro") == 1)
        {
            hydro3.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(true);
        }
        else
        {
            hydro3.SetActive(false);
        }
        //modif
        if (PlayerPrefs.GetInt("4Hydro") == 1)
        {
            hydro4.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(false);
            maxHydro.SetActive(true);
        }
        else
        {
            hydro4.SetActive(false);
        }
    }

    private void Update()
    {
        if (PlayerPrefs.GetFloat("RandomWeather") == 1)
        {
            hydroEnergyAmount = 3333f;
            airEnergyAmount = 1333f;
            solarEnergyAmount = 766f; 
        }
        if (PlayerPrefs.GetFloat("RandomWeather") == 2 || PlayerPrefs.GetFloat("RandomWeather") == 4)
        {
            hydroEnergyAmount = 3333f;
            airEnergyAmount = 1333f;
            solarEnergyAmount = 550f; 
        }
        if (PlayerPrefs.GetFloat("RandomWeather") == 4)
        {
            hydroEnergyAmount = 3702f;
            airEnergyAmount = 1333f;
            solarEnergyAmount = 550f;
        }
        if (PlayerPrefs.GetFloat("RandomWeather") == 3)
        {
            hydroEnergyAmount = 3333f;
            airEnergyAmount = 1666f;
            solarEnergyAmount = 550f;
        }

        //cata energie pe o secunda produce o turbina; 2.5 secunde o ora
        //airEnergyAmount = 4f; //cand e windy
        gameTime = PlayerPrefs.GetFloat("TotalTime");
        if (airEnergy < 80000 && PlayerPrefs.GetInt("1WindTurbine") == 1)
            airEnergy += airEnergyAmount * Time.deltaTime;
        if (airEnergy1 < 80000 && PlayerPrefs.GetInt("2WindTurbine") == 1)
            airEnergy1 += airEnergyAmount * Time.deltaTime;
        if (airEnergy2 < 80000 && PlayerPrefs.GetInt("3WindTurbine") == 1)
            airEnergy2 += airEnergyAmount * Time.deltaTime;
        if (airEnergy3 < 80000 && PlayerPrefs.GetInt("4WindTurbine") == 1)
            airEnergy3 += airEnergyAmount * Time.deltaTime;
        if (airEnergy4 < 80000 && PlayerPrefs.GetInt("5WindTurbine") == 1)
            airEnergy4 += airEnergyAmount * Time.deltaTime;
        if (airEnergy5 < 80000 && PlayerPrefs.GetInt("6WindTurbine") == 1)
            airEnergy5 += airEnergyAmount * Time.deltaTime;
        if (airEnergy6 < 80000 && PlayerPrefs.GetInt("7WindTurbine") == 1)
            airEnergy6 += airEnergyAmount * Time.deltaTime;
        if (airEnergy7 < 80000 && PlayerPrefs.GetInt("8WindTurbine") == 1)
            airEnergy7 += airEnergyAmount * Time.deltaTime;
        if (airEnergy8 < 80000 && PlayerPrefs.GetInt("9WindTurbine") == 1)
            airEnergy8 += airEnergyAmount * Time.deltaTime;
        if (airEnergy9 < 80000 && PlayerPrefs.GetInt("10WindTurbine") == 1)
            airEnergy9 += airEnergyAmount * Time.deltaTime;

        if (gameTime < 19 && gameTime > 7)
        {
            if (solarEnergy < 33000)
                solarEnergy += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy1 < 33000 && PlayerPrefs.GetInt("2Solar") == 1)
                solarEnergy1 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy2 < 33000 && PlayerPrefs.GetInt("3Solar") == 1)
                solarEnergy2 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy3 < 33000 && PlayerPrefs.GetInt("4Solar") == 1)
                solarEnergy3 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy4 < 33000 && PlayerPrefs.GetInt("5Solar") == 1)
                solarEnergy4 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy5 < 33000 && PlayerPrefs.GetInt("6Solar") == 1)
                solarEnergy5 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy6 < 33000 && PlayerPrefs.GetInt("7Solar") == 1)
                solarEnergy6 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy7 < 33000 && PlayerPrefs.GetInt("8Solar") == 1)
                solarEnergy7 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy8 < 33000 && PlayerPrefs.GetInt("9Solar") == 1)
                solarEnergy8 += solarEnergyAmount * Time.deltaTime;
            if (solarEnergy9 < 33000 && PlayerPrefs.GetInt("10Solar") == 1)
                solarEnergy9 += solarEnergyAmount * Time.deltaTime;
            collectAllSolar.interactable = true;
        }
        else
            collectAllSolar.interactable = false;

        if (hydroEnergy1 < 200000 && PlayerPrefs.GetInt("1Hydro") == 1)
            hydroEnergy1 += hydroEnergyAmount * Time.deltaTime;
        if (hydroEnergy2 < 200000 && PlayerPrefs.GetInt("2Hydro") == 1)
            hydroEnergy2 += hydroEnergyAmount * Time.deltaTime;
        if (hydroEnergy3 < 200000 && PlayerPrefs.GetInt("3Hydro") == 1)
            hydroEnergy3 += hydroEnergyAmount * Time.deltaTime;
        if (hydroEnergy4 < 200000 && PlayerPrefs.GetInt("4Hydro") == 1)
            hydroEnergy4 += hydroEnergyAmount * Time.deltaTime;

        if (PlayerPrefs.GetInt("AllBuy") == 3)
        { 
            Resources.text = "MAIN POWER RESOURCE: GREEN RENEWABLE ENERGY";
            Resources.color = Color.green;
        }
    }

    public void Exchange()
    {
        float price = 0.5f;
        totalDollars += price * totalEnergy;
        totalEnergy = 0f;
        PlayerPrefs.SetFloat("TotalEnergy", totalEnergy);
        PlayerPrefs.SetFloat("TotalDollars", totalDollars);
        energyText.text = (int)totalEnergy + "";
        dollarText.text = (int)totalDollars + "";
    }

    //wind //TREBUIE DOAR SA SCAD DIN DOLARI AICI LA WIND SOLAR SI HYDRO SI SA STABILESC PRETU PE UI TEXT
    public void Buy1WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine1.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(true);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("1WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        } 
        else
            notEnough.SetActive(true);
    }

    public void Buy2WindTurbine() 
    {
        if (totalDollars >= 400000)
        {
            windTurbine2.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(true);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("2WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy3WindTurbine() 
    {
        if (totalDollars >= 400000)
        {
            windTurbine3.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(true);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("3WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy4WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine4.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(true);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("4WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy5WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine5.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(true);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("5WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy6WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine6.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(true);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("6WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy7WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine7.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(true);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("7WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy8WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine8.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(true);
            windTurbineYes10.SetActive(false);
            PlayerPrefs.SetInt("8WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy9WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine9.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(true);
            PlayerPrefs.SetInt("9WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void Buy10WindTurbine()
    {
        if (totalDollars >= 400000)
        {
            windTurbine10.SetActive(true);
            windTurbineYes1.SetActive(false);
            windTurbineYes2.SetActive(false);
            windTurbineYes3.SetActive(false);
            windTurbineYes4.SetActive(false);
            windTurbineYes5.SetActive(false);
            windTurbineYes6.SetActive(false);
            windTurbineYes7.SetActive(false);
            windTurbineYes8.SetActive(false);
            windTurbineYes9.SetActive(false);
            windTurbineYes10.SetActive(false);
            maxWind.SetActive(true);
            PlayerPrefs.SetInt("10WindTurbine", 1);
            totalDollars -= 400000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
            PlayerPrefs.SetInt("AllBuy", 1);
        }
        else
            notEnough.SetActive(true);
    }

    //solar
    public void SolarBuy2()
    {
        if (totalDollars >= 100000)
        {
            solar2.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(true);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("2Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy3()
    {
        if (totalDollars >= 100000)
        {
            solar3.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(true);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("3Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy4()
    {
        if (totalDollars >= 100000)
        {
            solar4.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(true);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("4Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy5()
    {
        if (totalDollars >= 100000)
        {
            solar5.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(true);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("5Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy6()
    {
        if (totalDollars >= 100000)
        {
            solar6.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(true);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("6Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy7()
    {
        if (totalDollars >= 100000)
        {
            solar7.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(true);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("7Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy8()
    {
        if (totalDollars >= 100000)
        {
            solar8.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(true);
            solarYes10.SetActive(false);
            PlayerPrefs.SetInt("8Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy9()
    {
        if (totalDollars >= 100000)
        {
            solar9.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(true);
            PlayerPrefs.SetInt("9Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void SolarBuy10()
    {
        if (totalDollars >= 100000)
        {
            solar10.SetActive(true);
            solarYes2.SetActive(false);
            solarYes3.SetActive(false);
            solarYes4.SetActive(false);
            solarYes5.SetActive(false);
            solarYes6.SetActive(false);
            solarYes7.SetActive(false);
            solarYes8.SetActive(false);
            solarYes9.SetActive(false);
            solarYes10.SetActive(false);
            maxSolar.SetActive(true);
            PlayerPrefs.SetInt("10Solar", 1);
            totalDollars -= 100000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
            PlayerPrefs.SetInt("AllBuy", 2);
        }
        else
            notEnough.SetActive(true);
    }

    //hydro
    public void HydroBuy1()
    {
        if (totalDollars >= 1000000)
        {
            hydro1.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(true);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(false);
            PlayerPrefs.SetInt("1Hydro", 1);
            totalDollars -= 1000000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void HydroBuy2()
    {
        if (totalDollars >= 1000000)
        {
            hydro2.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(true);
            hydroYes4.SetActive(false);
            PlayerPrefs.SetInt("2Hydro", 1);
            totalDollars -= 1000000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void HydroBuy3()
    {
        if (totalDollars >= 1000000)
        {
            hydro3.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(true);
            PlayerPrefs.SetInt("3Hydro", 1);
            totalDollars -= 1000000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
        }
        else
            notEnough.SetActive(true);
    }

    public void HydroBuy4()
    {
        if (totalDollars >= 1000000)
        {
            hydro4.SetActive(true);
            hydroYes1.SetActive(false);
            hydroYes2.SetActive(false);
            hydroYes3.SetActive(false);
            hydroYes4.SetActive(false);
            maxHydro.SetActive(true);
            PlayerPrefs.SetInt("4Hydro", 1);
            totalDollars -= 1000000;
            PlayerPrefs.SetFloat("TotalDollars", totalDollars);
            dollarText.text = (int)totalDollars + "";
            notEnough.SetActive(false);
            PlayerPrefs.SetInt("AllBuy", 3);
        }
        else
            notEnough.SetActive(true);
    }

    public void CollectAirEnergy1()
    {
        totalEnergy += airEnergy;
        airEnergy = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAirEnergy2()
    {
        totalEnergy += airEnergy1;
        airEnergy1 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAirEnergy3()
    {
        totalEnergy += airEnergy2;
        airEnergy2 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAirEnergy4()
    {
        totalEnergy += airEnergy3;
        airEnergy3 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAirEnergy5()
    {
        totalEnergy += airEnergy4;
        airEnergy4 = 0f;
        energyText.text = (int)totalEnergy + "";
    }
    public void CollectAirEnergy6()
    {
        totalEnergy += airEnergy5;
        airEnergy5 = 0f;
        energyText.text = (int)totalEnergy + "";
    }
    public void CollectAirEnergy7()
    {
        totalEnergy += airEnergy6;
        airEnergy6 = 0f;
        energyText.text = (int)totalEnergy + "";
    }
    public void CollectAirEnergy8()
    {
        totalEnergy += airEnergy7;
        airEnergy7 = 0f;
        energyText.text = (int)totalEnergy + "";
    }
    public void CollectAirEnergy9()
    {
        totalEnergy += airEnergy8;
        airEnergy8 = 0f;
        energyText.text = (int)totalEnergy + "";
    }
    public void CollectAirEnergy10()
    {
        totalEnergy += airEnergy9;
        airEnergy9 = 0f;
        energyText.text = (int)totalEnergy + "";
    }



    public void CollectSolarEnergy1()
    {
            totalEnergy += solarEnergy;
            solarEnergy = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy2()
    {
            totalEnergy += solarEnergy1;
            solarEnergy1 = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy3()
    {
            totalEnergy += solarEnergy2;
            solarEnergy2 = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy4()
    {
            totalEnergy += solarEnergy3;
            solarEnergy3 = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy5()
    {
            totalEnergy += solarEnergy4;
            solarEnergy4 = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy6()
    {
            totalEnergy += solarEnergy5;
            solarEnergy5 = 0f;
            energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy7()
    {
        totalEnergy += solarEnergy6;
        solarEnergy6 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy8()
    {
        totalEnergy += solarEnergy7;
        solarEnergy7 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy9()
    {
        totalEnergy += solarEnergy8;
        solarEnergy8 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectSolarEnergy10()
    {
        totalEnergy += solarEnergy9;
        solarEnergy9 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectHydroEnergy1()
    {
        totalEnergy += hydroEnergy1;
        hydroEnergy1 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectHydroEnergy2()
    {
        totalEnergy += hydroEnergy2;
        hydroEnergy2 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectHydroEnergy3()
    {
        totalEnergy += hydroEnergy3;
        hydroEnergy3 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectHydroEnergy4()
    {
        totalEnergy += hydroEnergy4;
        hydroEnergy4 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAllAir()
    {
        totalEnergy += airEnergy + airEnergy1 + airEnergy2 + airEnergy3 + airEnergy4 + airEnergy5 + airEnergy6 + airEnergy7 + airEnergy8 + airEnergy9;
        airEnergy = 0f;
        airEnergy1 = 0f;
        airEnergy2 = 0f;
        airEnergy3 = 0f;
        airEnergy4 = 0f;
        airEnergy5 = 0f;
        airEnergy6 = 0f;
        airEnergy7 = 0f;
        airEnergy8 = 0f;
        airEnergy9 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAllSolar()
    {
        totalEnergy += solarEnergy + solarEnergy1 + solarEnergy2 + solarEnergy3 + solarEnergy4 + solarEnergy5 + solarEnergy6 + solarEnergy7 + solarEnergy8 + solarEnergy9;
        solarEnergy = 0f;
        solarEnergy1 = 0f;
        solarEnergy2 = 0f;
        solarEnergy3 = 0f;
        solarEnergy4 = 0f;
        solarEnergy5 = 0f;
        solarEnergy6 = 0f;
        solarEnergy7 = 0f;
        solarEnergy8 = 0f;
        solarEnergy9 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void CollectAllHydro()
    {
        totalEnergy += hydroEnergy1 + hydroEnergy2 + hydroEnergy3 + hydroEnergy4;
        hydroEnergy1 = 0f;
        hydroEnergy2 = 0f;
        hydroEnergy3 = 0f;
        hydroEnergy4 = 0f;
        energyText.text = (int)totalEnergy + "";
    }

    public void OnApplicationQuit()
    {
        PlayerPrefs.SetFloat("AirEnergy", airEnergy);
        PlayerPrefs.SetFloat("AirEnergy1", airEnergy1);
        PlayerPrefs.SetFloat("AirEnergy2", airEnergy2);
        PlayerPrefs.SetFloat("AirEnergy3", airEnergy3);
        PlayerPrefs.SetFloat("AirEnergy4", airEnergy4);
        PlayerPrefs.SetFloat("AirEnergy5", airEnergy5);
        PlayerPrefs.SetFloat("AirEnergy6", airEnergy6);
        PlayerPrefs.SetFloat("AirEnergy7", airEnergy7);
        PlayerPrefs.SetFloat("AirEnergy8", airEnergy8);
        PlayerPrefs.SetFloat("AirEnergy9", airEnergy9);

        PlayerPrefs.SetFloat("SolarEnergy", solarEnergy);
        PlayerPrefs.SetFloat("SolarEnergy1", solarEnergy1);
        PlayerPrefs.SetFloat("SolarEnergy2", solarEnergy2);
        PlayerPrefs.SetFloat("SolarEnergy3", solarEnergy3);
        PlayerPrefs.SetFloat("SolarEnergy4", solarEnergy4);
        PlayerPrefs.SetFloat("SolarEnergy5", solarEnergy5);
        PlayerPrefs.SetFloat("SolarEnergy6", solarEnergy6);
        PlayerPrefs.SetFloat("SolarEnergy7", solarEnergy7);
        PlayerPrefs.SetFloat("SolarEnergy8", solarEnergy8);
        PlayerPrefs.SetFloat("SolarEnergy9", solarEnergy9);

        PlayerPrefs.SetFloat("HydroEnergy1", hydroEnergy1);
        PlayerPrefs.SetFloat("HydroEnergy2", hydroEnergy2);
        PlayerPrefs.SetFloat("HydroEnergy3", hydroEnergy3);
        PlayerPrefs.SetFloat("HydroEnergy4", hydroEnergy4);

        PlayerPrefs.SetFloat("TotalEnergy", totalEnergy);
        PlayerPrefs.SetFloat("TotalDollars", totalDollars);
    }
}
