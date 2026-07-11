using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PizzaDecorator : Pizza
{
    public virtual string getDesc()
    {
        return "Toppings";
    }

    public virtual double getPrice()
    {
        return 0;
    }
}
