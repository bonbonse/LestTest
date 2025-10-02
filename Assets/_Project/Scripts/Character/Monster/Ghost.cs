using Lestest.Manager.Notification;
using Lestest.Weapon;

namespace Lestest.Character.Monster
{
    public class Ghost : Monster
    {
        public override Weapon.Weapon RewardWeapon
        {
            get => new Weapon.Sword();
        }

        /**
         * У призрака есть скрытая атака
         */
        protected override int _GetAttackFullDamage(Player.Player player)
        {
            int damage = _damage;
            int playerAgility = player.GetAgility();
            if (_agility > playerAgility)
            {
                damage += 1;
                NotificationManager.Notify(
                    "Призрак использует 'Скрытую атаку'. +1 к урону",
                    NotificationType.Monster
                    );
            }
            return damage;
        }
    }

}
