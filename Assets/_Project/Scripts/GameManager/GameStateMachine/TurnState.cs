using UnityEngine;
using System.Collections;
using Lestest.Character.Player;
using Lestest.Character.Monster;
using Lestest.Manager.Notification;

namespace Lestest.Manager.GameStateMachine
{
    public class TurnState : IGameState
    {
        private GameStateMachine _stateMachine;

        private bool _isPlayerTurn = true;

        protected Player _player;
        protected Monster _monster;

        // Время между атаками
        private float _time = 2f;

        // Счетчик атак для определения хода
        private int _countAttack = 0;

        public TurnState(GameStateMachine machine)
        {
            _stateMachine = machine;
        }

        public void EnterState()
        {
            _countAttack = 0;

            _player = GameManager.Instance.Player;
            _monster = GameManager.Instance.SpawnNewMonster();

            // Определяем кто первый ходит
            _isPlayerTurn = _player.GetAgility() >= _monster.GetAgility();

            // Начало ходов
            _stateMachine.StartCoroutine(WaitAndAttack());
        }

        public void ExitState()
        {
            _stateMachine.StopAllCoroutines();
            GameManager.Instance.TurnNumber = 0;
        }

        IEnumerator WaitAndAttack()
        {
            // Ждем и бьём по очереди
            yield return new WaitForSeconds(_time);
            if (_countAttack % 2 == 0)
            {
                // Герой и монстр ударили друг друга - меняем ход
                GameManager.Instance.TurnNumber++;
                NotificationManager.Notify("Ход номер " + GameManager.Instance.TurnNumber, NotificationType.Main);
            }

            if (_isPlayerTurn)
            {
                _countAttack++;
                _player.Attack(_monster);
            }
            else
            {
                _countAttack++;
                _monster.Attack(_player);
            }

            if (_monster.IsDead || _player.IsDead)
            {
                EndingBattle();
                yield return null;
            }
            else
            {
                _stateMachine.StartCoroutine(WaitAndAttack());
            }

            _isPlayerTurn = !_isPlayerTurn;
        }

        private void EndingBattle()
        {
            if (!_player.IsDead)
            {
                // Восстонавливаем здоровье до максимума
                GameManager.VictoryInBattle();
            }
            else
            {
                // Иначе победил монстр
                GameManager.Loss();
            }
            _stateMachine.ChangeState(_stateMachine.MenuState);
        }
    }

}
