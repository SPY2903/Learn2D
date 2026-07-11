using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ScriptableObject",menuName = "ScriptableObject/Test")]
public class TestScripableObject : ScriptableObject
{
    public int _health = 100;
    [SerializeField]
    private int _maxHealth = 100;
    [System.NonSerialized]
    public UnityEvent<int> _healthChangeEvent;

    private void OnEnable()
    {
        _health = _maxHealth;
        if (_healthChangeEvent == null)
            _healthChangeEvent = new UnityEvent<int>();
    }

    public void DecreaseHealth(int amount)
    {
        _health -= amount;
        _healthChangeEvent.Invoke(_health);
    }
}
