using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestStatePattern : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Robot robot = new Robot();
        robot.walk();
        robot.cook();
        robot.walk();
        robot.off();

        robot.walk();
        robot.off();
        robot.cook();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
