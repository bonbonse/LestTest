namespace Lestest.Weapon
{
    public abstract class Weapon
    {
        public abstract int Damage { get; }
        public abstract string Name { get; }
        public abstract WeaponDamageType DamageType { get; }
    }

}
