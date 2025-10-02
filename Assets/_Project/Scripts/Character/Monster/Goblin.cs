using Lestest.Manager.Notification;
using Lestest.Weapon;

namespace Lestest.Character.Monster
{
    public class Goblin : Monster
    {
        public override Weapon.Weapon RewardWeapon
        {
            get => new Weapon.Dagger();
        }
    }

}
