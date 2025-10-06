using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGScroll : MonoBehaviour
{
    public float speed = 4f;
    private Vector3 StartPosition;
    public GameObject startposobj;

    void Start()
    {
        StartPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (PlayerPrefs.GetFloat("RandomWeather") == 3)
            transform.Translate(Vector3.left * 70f * Time.deltaTime);
        else
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < -1490)
        {
            StartPosition = startposobj.transform.position;
            transform.position = StartPosition;
        }
    }
}
