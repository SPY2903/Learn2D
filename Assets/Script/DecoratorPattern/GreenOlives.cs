using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenOlives : PizzaDecorator
{
    private readonly Pizza pizza;
    public GreenOlives(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", GreenOlives (5.47)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 5.47;
    }
}
