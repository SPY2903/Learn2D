using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RomaTomatoes : PizzaDecorator
{
    private readonly Pizza pizza;
    public RomaTomatoes(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", RomaTomatoes (5.20)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 5.20;
    }
}
