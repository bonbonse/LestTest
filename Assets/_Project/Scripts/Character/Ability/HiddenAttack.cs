using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;

namespace Lestest.Character.Ability
{
    public class HiddenAttack : Ability
    {
        public override AbilityType AbilityType { get => AbilityType.Damage; }
        public override PlayerClass PlayerClass { get => PlayerClass.Robber; }
        public override string Name { get => "Скрытая атака"; }
        public override int UseAbility()
        {
            int damage = 0;
            if (GameManager.Instance.TurnNumber == 1)
            {
                Player.Player player = GameManager.Instance.Player;
                Monster.Monster monster = GameManager.Instance.Monster;

                int playerAgility = player.GetAgility();
                int monsterAgility = monster.GetAgility();

                if (playerAgility > monsterAgility)
                {
                    damage = 1;
                    NotificationManager.Notify(Name + " увеличивает урон на " + damage, NotificationType.Info);
                }
            }
            
            return damage;
        }
    }
}

