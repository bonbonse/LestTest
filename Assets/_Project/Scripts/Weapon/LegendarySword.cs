using UnityEngine;

namespace Lestest.Weapon
{
    public class LegendarySword : Weapon
    {
        private int _damage = 10;
        private string _name = "Легендарный меч";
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

