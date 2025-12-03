using UnityEngine;

public class HealButton : ButtonClickEvent
{
    private const int HealValue = 10;

    [SerializeField] private Health _health;

    public override void HandleClick()
    {
        _health.Heal(HealValue);
    }
}
