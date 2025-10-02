using UnityEngine;

namespace Lestest.Weapon
{
    public class Axe : Weapon
    {
        private int _damage = 4;
        private string _name = "Топор";
        private WeaponDamageType _damageType = WeaponDamageType.Chopping;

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

