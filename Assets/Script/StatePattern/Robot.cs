using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Robot : RoboticState
{
    private RoboticState roboticOn;
    private RoboticState roboticCook;
    private RoboticState roboticOff;

    private RoboticState state;
    public Robot()
    {
        this.roboticOn = new RoboticOn(this);
        this.roboticCook = new RoboticCook(this);
        this.roboticOff = new RoboticOff(this);
        this.state = roboticOn;
    }
    public void setRoboticState(RoboticState state)
    {
        this.state = state;
    }

    public void walk()
    {
        state.walk();
    }
    public void cook()
    {
        state.cook();
    }

    public void off()
    {
        state.off();
    }
    public RoboticState getRoboticOn()
    {
        return roboticOn;
    }
    public void setRoboticOn(RoboticState robticOn)
    {
        this.roboticOn = robticOn;
    }
    public RoboticState getRoboticCook()
    {
        return roboticCook;
    }
    public void setRoboticCook(RoboticState roboticCook)
    {
        this.roboticCook = roboticCook;
    }
    public RoboticState getRoboticOff()
    {
        return this.roboticOff;
    }
    public void sedRoboticOff(RoboticState roboticOff)
    {
        this.roboticOff = roboticOff;
    }
    public RoboticState getState()
    {
        return this.state;
    }
    public void setState(RoboticState state)
    {
        this.state = state;
    }
}
