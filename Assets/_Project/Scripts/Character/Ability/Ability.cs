using Lestest.Character.Player;
using Lestest.Manager;

namespace Lestest.Character.Ability
{
    public abstract class Ability
    {
        public abstract AbilityType AbilityType { get; }
        public abstract PlayerClass PlayerClass { get; }
        public abstract string Name { get; }

        /** 
         * Использовать способность
         */
        public abstract int UseAbility();
    }
}

