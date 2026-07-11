using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestStrategyPattern : MonoBehaviour
{
    TextEditer textEditer;
    TextFormatter UpperFormat;
    TextFormatter LowerFormat;
    // Start is called before the first frame update
    void Start()
    {
        UpperFormat = new CaptextFormatter();

        textEditer = new TextEditer(UpperFormat);
        textEditer.publishText("my name is spy");

        LowerFormat = new LowerTextFormatter();
        textEditer = new TextEditer(LowerFormat);
        textEditer.publishText("MY NAME IS SPY");
    }
}
