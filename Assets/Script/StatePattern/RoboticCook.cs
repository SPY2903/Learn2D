using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoboticCook : RoboticState
{
    private readonly Robot robot;
    public RoboticCook(Robot robot)
    {
        this.robot = robot;
    }
    public void walk()
    {
        Debug.Log("Walking...");
        robot.setRoboticState(robot.getRoboticOn());
    }
    public void cook()
    {
        Debug.Log("Cooking...");
    }

    public void off()
    {
        Debug.Log("Robot is swiched off");
    }
}
