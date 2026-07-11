using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LowerTextFormatter : TextFormatter
{
    public void format(string text)
    {
        Debug.Log("[LowerTextFormatter]: " + text.ToLower());
    }
}
