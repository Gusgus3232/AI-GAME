namespace ArenaSurvivor
{
    /// <summary>Contract for objects that can receive gameplay damage.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount);
    }
}
