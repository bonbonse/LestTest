using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class StoneSkin : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.Protection; }
        public override PlayerClass PlayerClass { get => PlayerClass.Barbarian; }
        public override string Name { get => "Каменная кожа"; }
        public override int UseAbility()
        {
            Player.Player player = GameManager.Instance.Player;

            int damage = -player.GetEndurance();
            NotificationManager.Notify(Name + " меняет урон на " + damage, NotificationType.Info);

            return damage;
        }
    }
}

