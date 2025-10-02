using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class Shield : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.Protection; }
        public override PlayerClass PlayerClass { get => PlayerClass.Warrior; }
        public override string Name { get => "ўит"; }
        public override int UseAbility()
        {
            int damage = 0;

            Player.Player player = GameManager.Instance.Player;
            Monster.Monster monster = GameManager.Instance.Monster;

            int playerStrength = player.GetStrength();
            int monsterStrength = monster.GetStrength();
            if (playerStrength > monsterStrength)
            {
                damage = -3;
                NotificationManager.Notify(Name + " мен€ет урон на " + damage, NotificationType.Info);
            }

            return damage;
        }
    }
}

