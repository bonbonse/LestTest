using Lestest.Manager;
using Lestest.Manager.Notification;
using Lestest.Weapon;

namespace Lestest.Character.Monster
{
    public class Dragon : Monster
    {
        private const int _fireDamage = 3;
        public override Weapon.Weapon RewardWeapon
        {
            get => new Weapon.LegendarySword();
        }
        /**
         * У дракона есть огненное дыхание
         */
        protected override int _GetAttackFullDamage(Player.Player player)
        {
            int damage = _damage;

            if (GameManager.Instance.TurnNumber % 3 == 0)
            {
                damage += _fireDamage;

                NotificationManager.Notify(
                    "Дракон использует 'Огненное дыхание'. +" + _fireDamage + " к урону",
                    NotificationType.Monster
                );
            }

            return damage;
        }
    }

}
