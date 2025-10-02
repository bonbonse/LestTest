using UnityEngine;

namespace Lestest.Weapon
{
    public class Bat : Weapon
    {
        private int _damage = 3;
        private string _name = "Дубина";
        private WeaponDamageType _damageType = WeaponDamageType.Crushing;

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

