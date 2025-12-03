
using UnityEngine;

public class TakeDamageButton : ButtonClickEvent
{
    private const int Damage = 25;

    [SerializeField] private Health _health;

    public override void HandleClick()
    {
        _health.TakeDamage(Damage);
    }
}
