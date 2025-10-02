using Lestest.Manager.Notification;
using Lestest.Weapon;

namespace Lestest.Character.Monster
{
    public class Slime : Monster
    {
        public override Weapon.Weapon RewardWeapon
        {
            get => new Weapon.Spear();
        }
        /** 
         * Переопределять в потомках
         * Рассчет получения урона
         * damage - урон от стартовых характеристик и бонусов от способностей
         * weaponDamage - Урон от оружия
         * weaponDamageType - Тип урона от оружия
         */
        protected override int _CalculateTakeDamage(int damage, int weaponDamage, WeaponDamageType weaponDamageType)
        {
            if (weaponDamageType == WeaponDamageType.Chopping)
            {
                // Рубящий урон не наносит урона
                weaponDamage = 0;
            }
            int fullDamage = weaponDamage + damage;

            NotificationManager.Notify(
                "Игрок наносит " + _name + " " + damage + " урона от характеристик и способностей"
                , NotificationType.Player
                );
            NotificationManager.Notify(
                "Игрок наносит " + _name + " " + weaponDamage + " урона оружием",
                NotificationType.Player
                );

            return fullDamage;
        }
    }

}
