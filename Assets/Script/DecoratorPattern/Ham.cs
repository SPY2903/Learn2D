using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ham : PizzaDecorator
{
    private readonly Pizza pizza;
    public Ham(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", Ham (18.12)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 18.12;
    }
}
