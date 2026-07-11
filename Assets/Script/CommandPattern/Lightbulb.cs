using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lightbulb : MonoBehaviour
{
    bool isPowerOn = false;
    public void TogglePower()
    {
        if (!isPowerOn)
        {
            Debug.Log("Power on");
            isPowerOn = true;
        }
        else
        {
            Debug.Log("Power off");
            isPowerOn = false;
        }
    }
}
