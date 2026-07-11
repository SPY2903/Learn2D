using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DecreaseHealth : MonoBehaviour
{
    [SerializeField] private int _healthDecreaseAmount = 10;
    [SerializeField] private TestScripableObject testScripableObject;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            testScripableObject.DecreaseHealth(_healthDecreaseAmount);
            Debug.Log("hi");
        }
    }

}
