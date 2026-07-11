using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedOnions : PizzaDecorator
{
    private readonly Pizza pizza;
    public RedOnions(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", RedOnions (3.75)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 3.75;
    }
}
