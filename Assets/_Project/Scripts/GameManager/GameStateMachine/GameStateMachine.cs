using Lestest.Character.Monster;
using Lestest.Character.Player;
using UnityEngine;

namespace Lestest.Manager.GameStateMachine
{
    public class GameStateMachine : MonoBehaviour
    {
        private IGameState currentState;

        // Конкретные состояния
        public MenuState MenuState { get; private set; }
        public TurnState TurnState { get; private set; }

        private void Awake()
        {
            // Инициализация состояний
            MenuState = new MenuState(this);
            TurnState = new TurnState(this);
        }

        private void Start()
        {
            // Запускаем игру
            GameManager.StartNewGame();
            // Начинаем с меню
            ChangeState(MenuState);
        }

        public void ChangeState(IGameState newState)
        {
            currentState?.ExitState();
            currentState = newState;
            currentState?.EnterState();
        }
    }

}
