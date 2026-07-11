using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextEditer
{
    private readonly TextFormatter textFormatter;
    public TextEditer(TextFormatter textFormatter)
    {
        this.textFormatter = textFormatter;
    }
    public void publishText(string text)
    {
        textFormatter.format(text);
    }
}
