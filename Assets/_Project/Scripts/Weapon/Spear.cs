using UnityEngine;

namespace Lestest.Weapon
{
    public class Spear : Weapon
    {
        private int _damage = 3;
        private string _name = "Копье";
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

