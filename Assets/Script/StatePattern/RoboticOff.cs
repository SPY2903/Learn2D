using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoboticOff : RoboticState
{
    private readonly Robot robot;
    public RoboticOff(Robot robot)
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
        Debug.Log("Cannot cook at off state.");
    }

    public void off()
    {
        Debug.Log("Already swiched off...");
    }
}
