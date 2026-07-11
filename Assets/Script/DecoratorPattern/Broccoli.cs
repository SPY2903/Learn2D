using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Broccoli : PizzaDecorator
{
    private readonly Pizza pizza;
    public Broccoli(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Broccoli (9.25)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 9.25;
    }
}
