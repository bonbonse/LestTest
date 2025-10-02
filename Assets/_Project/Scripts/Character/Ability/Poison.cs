using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class Poison : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.Damage; }
        public override PlayerClass PlayerClass { get => PlayerClass.Robber; }
        public override string Name { get => "яд"; }
        public override int UseAbility()
        {
            int damage = GameManager.Instance.TurnNumber - 1;
            NotificationManager.Notify(Name + " увеличивает урон на " + damage, NotificationType.Info);

            return damage;
        }
    }
}

