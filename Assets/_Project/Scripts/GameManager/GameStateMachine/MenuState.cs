using Lestest.Character.Player;
using Lestest.UI;
using UnityEngine;

namespace Lestest.Manager.GameStateMachine
{
    public class MenuState : IGameState
    {
        private GameStateMachine _stateMachine;

        private MenuUI _menuUI;

        public MenuState(GameStateMachine machine)
        {
            _stateMachine = machine;
        }

        public void EnterState()
        {
            if (!_menuUI)
            {
                InitMenuUI();
            }

            if (GameManager.Instance.RewardWeapon != null)
            {
                // Показать награду если есть
                _menuUI.ShowReward(true);
            }

            if (GameManager.Instance.Player.CanLevelUp())
            {
                // Выбор класса
                _menuUI.ShowClassSelection(true);
            }
        }

        public void ExitState()
        {
            GameManager.PrintCarePlayerInfo();
        }

        /**
         * Инициализирует пользовательский интерфейс
         */
        private void InitMenuUI()
        {
            this._menuUI = GameManager.Instance.GetMenuUI();
            if (this._menuUI == null)
            {
                Debug.LogError("Не проинициализировали MenuUI в GameManager");
            }

            _menuUI.OnSelectedClass += _HandleSelectClass;
            _menuUI.OnGiveReward += _HandleRewardChoice;
        }

        /**
         * Срабатывает при выборе класса
         */
        private void _HandleSelectClass(PlayerClass playerClass)
        {
            _menuUI.ShowClassSelection(false);
            GameManager.Instance.Player.AddClass(playerClass);
            _stateMachine.ChangeState(_stateMachine.TurnState);
        }
        /**
         * Срабатывает при выборе - получать награду или нет
         */
        private void _HandleRewardChoice(Weapon.Weapon newWeapon)
        {
            _menuUI.ShowReward(false);
            if (newWeapon != null)
            {
                // Меняем оружие только когда пользователь захотел этого
                GameManager.Instance.Player.SetNewWeapon(newWeapon);
            }
            // Зануляем награду
            GameManager.Instance.RewardWeapon = null;


            if (!GameManager.Instance.Player.CanLevelUp())
            {
                // Уровень повысить нельзя, значит не предлагаем это делать и начинаем бой
                _stateMachine.ChangeState(_stateMachine.TurnState);
            }
        }
    }

}
