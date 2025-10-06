using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NavigationScript : MonoBehaviour
{
    public GameObject mainPanel;

    public void NavigateDown()
    {
        //mainPanel.transform.Translate(0f, 117f, 0f);
        LeanTween.moveY(mainPanel, 117, 0.5f);
    }
    public void NavigateUp()
    {
        //mainPanel.transform.Translate(0f, 117f, 0f);
        LeanTween.moveY(mainPanel, 1f, 0.5f);
    }

    public void NavigateUp2()
    {
        LeanTween.moveY(mainPanel, -117, 0.5f);
    }
}
