using System;

public interface ITakeDamage
{
    float hp { get; set; }
    public void TakeDamage(float amount);
    public void AddHp(float amount);
    event Action TakeDamageAction;
}