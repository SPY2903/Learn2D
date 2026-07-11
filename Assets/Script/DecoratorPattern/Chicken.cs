using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chicken : PizzaDecorator
{
    private readonly Pizza pizza;
    public Chicken(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Chicken (12.75)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 12.75;
    }
}
