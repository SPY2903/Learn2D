using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleComand : ICommand
{
    Lightbulb _lightbulb;
    public ToggleComand(Lightbulb lightbulb)
    {
        _lightbulb = lightbulb;
    }
    public void Excecute()
    {
        _lightbulb.TogglePower();
    }

    public void Undo()
    {
        _lightbulb.TogglePower();
    }
}
