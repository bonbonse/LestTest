using UnityEngine;

namespace Lestest.Weapon
{
    public class Sword : Weapon
    {
        private int _damage = 3;
        private string _name = "Μεχ";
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

