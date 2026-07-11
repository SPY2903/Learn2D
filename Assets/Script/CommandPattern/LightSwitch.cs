using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch
{
    ICommand _icommand;
    public LightSwitch(ICommand command)
    {
        _icommand = command;
    }
    public void TogglePower()
    {
        _icommand.Excecute();
    }
}
