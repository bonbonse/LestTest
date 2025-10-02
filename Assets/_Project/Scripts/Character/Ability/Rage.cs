using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class Rage : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.Damage; }
        public override PlayerClass PlayerClass { get => PlayerClass.Barbarian; }
        public override string Name { get => "ярость"; }
        public override int UseAbility()
        {
            int damage = 0;
            if (GameManager.Instance.TurnNumber <= 3)
            {
                damage = 2;
            } 
            else
            {
                damage = -1;
            }
            NotificationManager.Notify(Name + " мен€ет урон на " + damage, NotificationType.Info);

            return damage;
        }
    }
}

