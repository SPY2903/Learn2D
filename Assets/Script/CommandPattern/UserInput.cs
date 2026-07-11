using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserInput : MonoBehaviour
{
    Lightbulb lightbulbb;
    LightSwitch lightSwitch;
    Invoker invoker;
    // Start is called before the first frame update
    void Start()
    {
        lightbulbb = new Lightbulb();
        invoker = new Invoker();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ICommand command = new ToggleComand(lightbulbb);
            invoker.AddCommand(command);    
        }else if (Input.GetKeyDown(KeyCode.Z))
        {
            invoker.UndoCommand();
        }
    }
}
