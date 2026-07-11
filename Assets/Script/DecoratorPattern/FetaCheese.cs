using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FetaCheese : PizzaDecorator
{
    private readonly Pizza pizza;
    public FetaCheese(Pizza pizza)
    {
        this.pizza = pizza;
    }
    public override string getDesc()
    {
        return pizza.getDesc() + ", FetaCheese (25.88)";
    }
    public override double getPrice()
    {
        return pizza.getPrice() + 25.88;
    }
}
