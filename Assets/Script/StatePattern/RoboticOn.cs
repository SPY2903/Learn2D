using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoboticOn : RoboticState
{
    private readonly Robot robot;
    public RoboticOn(Robot robot)
    {
        this.robot = robot;
    }
    public void walk()
    {
        Debug.Log("Walking...");
    }
    public void cook()
    {
        Debug.Log("Cooking...");
        robot.setRoboticState(robot.getRoboticCook());
    }

    public void off()
    {
        robot.setState(robot.getRoboticOff());
        Debug.Log("Robot is swiched off");
    }
}
