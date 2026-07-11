using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinach : PizzaDecorator
{
    private readonly Pizza pizza;
    public Spinach(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Spinach (7.92)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 7.92;
    }
}
