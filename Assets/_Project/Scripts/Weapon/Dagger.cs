using UnityEngine;

namespace Lestest.Weapon
{
    public class Dagger : Weapon
    {
        private int _damage = 2;
        private string _name = "Êèíæàë";
        private WeaponDamageType _damageType = WeaponDamageType.Pricking;

        public override int Damage
        {
            get => _damage;
        }

        public override string Name
        {
            get => _name;
        }
        public override WeaponDamageType DamageType
        {
            get => _damageType;
        }
    }
}

