using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaptextFormatter : TextFormatter
{
    public void format(string text)
    {
        Debug.Log("[CapTextFormatter]: " + text.ToUpper());
    }
}
