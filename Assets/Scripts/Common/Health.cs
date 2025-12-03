using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;

    public event Action<float> HealthChanged;

    public int MaxHealth { get; private set; }

    private int _health;

    private void Awake()
    {
        MaxHealth = _maxHealth;
    }

    private void Start()
    {
        _health = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            return;
        }

        _health = Mathf.Clamp(_health -= damage, 0, MaxHealth);

        HealthChanged?.Invoke(_health);
    }

    public void Heal(int value)
    {
        if (value < 0)
        {
            return;
        }

        _health = Mathf.Clamp(_health += value, 0, MaxHealth);

        HealthChanged?.Invoke(_health);
    }
}
