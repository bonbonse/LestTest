using UnityEngine;

namespace Lestest.Manager.GameStateMachine
{
    public interface IGameState
    {
        void EnterState();
        void ExitState();
    }

}
