using Lestest.Manager.Notification;
using Lestest.Weapon;

namespace Lestest.Character.Monster
{
    public class Golem : Monster
    {
        public override Weapon.Weapon RewardWeapon
        {
            get => new Weapon.Axe();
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
            int fullDamage = _damage;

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
