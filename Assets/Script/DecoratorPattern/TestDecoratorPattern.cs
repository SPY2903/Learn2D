using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestDecoratorPattern : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Pizza pizza = new SimplyVegPizza();
        pizza = new RomaTomatoes(pizza);
        pizza = new GreenOlives(pizza);
        pizza = new Spinach(pizza);
        Debug.Log("Desc : " + pizza.getDesc());
        Debug.Log("Price : " + pizza.getPrice());
        Debug.Log("======================================");
        pizza = new SimplyNonVegPizza();
        pizza = new Meat(pizza);
        pizza = new Cheese(pizza);
        pizza = new Ham(pizza);
        Debug.Log("Desc : " + pizza.getDesc());
        Debug.Log("Price : " + pizza.getPrice());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
