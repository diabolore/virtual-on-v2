namespace VirtualOnRevived.Core
{
    public interface IDamageable
    {
        float CurrentHealth { get; }
        bool IsDestroyed { get; }
        void TakeDamage(float amount);
    }
}
