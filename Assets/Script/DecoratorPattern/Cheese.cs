using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheese : PizzaDecorator
{
    private readonly Pizza pizza;
    public Cheese(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Cheese (20.72)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 20.72;
    }
}
