using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class ImpulseToAction : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.WeaponDamage; }
        public override PlayerClass PlayerClass { get => PlayerClass.Warrior; }
        public override string Name { get => "ѕорыв к действию"; }
        public override int UseAbility()
        {
            int damage = 0;
            if (GameManager.Instance.TurnNumber == 1)
            {
                Player.Player player = GameManager.Instance.Player;

                damage = player.GetWeaponDamage();
                NotificationManager.Notify(Name + " удваивает урон от оружи€ (" + damage + ")", NotificationType.Info);
            }

            return damage;
        }
    }
}

