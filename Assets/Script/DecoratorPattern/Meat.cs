using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meat : PizzaDecorator
{
    private readonly Pizza pizza;
    public Meat(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Meat (14.25)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 14.25;
    }
}
