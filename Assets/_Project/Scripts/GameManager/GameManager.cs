using Lestest.Character.Ability;
using Lestest.Character.Monster;
using Lestest.Character.Player;
using Lestest.Manager.Notification;
using Lestest.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Lestest.Manager
{
    public class GameManager : MonoBehaviour
    {
        // Singleton
        public static GameManager Instance;

        public Player Player { get; private set; }

        public Monster Monster { get; private set; }


        // Список возможных монстров
        [SerializeField]
        protected List<GameObject> _monsterPrefabs;

        [SerializeField]
        protected MenuUI _menuUI;
        //public RewardUI RewardUI;

        // Количество побед в боях для достижения победы в игре
        [SerializeField]
        private const int _countBattlesVictoryForWin = 5;
        // Количество побед в боях
        private int _currentCountBattlesVictory = 0;

        // Действующий ход, если идёт бой
        public int TurnNumber { get; set; }

        // Действующая награда - заполняется при смерти монстра. Обнуляется при получении
        public Weapon.Weapon RewardWeapon { get; set; } = null;

        private void Awake()
        {
            Instance = this;
        }

        /**
         *  Победа в сражении
         */
        public static void VictoryInBattle()
        {
            Instance.Player.RestoreHealthToMax();
            Instance._currentCountBattlesVictory++;
            if (Instance._currentCountBattlesVictory >= _countBattlesVictoryForWin)
            {
                Win();
            }
        }
        /**
         * Победа в игре
         */
        public static void Win()
        {
            NotificationManager.Notify("Вы победили в игре!", NotificationType.Main);
            StartNewGame();
        }
        /**
         * Игрок проиграл
         */
        public static void Loss()
        {
            NotificationManager.Notify("Вы проиграли - герой погиб:(", NotificationType.Main);
            StartNewGame();
        }
        /**
         * Начинает игру сначала
         */
        public static void StartNewGame()
        {
            NotificationManager.Notify("Новая игра началась!", NotificationType.Main);
            Instance.TurnNumber = 0;
            Instance.RewardWeapon = null;
            Instance._currentCountBattlesVictory = 0;
            // Находим игрока
            GameObject playerGameObject = GameObject.FindGameObjectWithTag("Player");
            if (playerGameObject != null)
            {
                Instance.Player = playerGameObject.GetComponent<Player>();
            }

            if (Instance.Monster != null)
            {
                // Убиваем монстра если он есть
                Destroy(Instance.Monster.gameObject);
            }
            Instance.Player.Initialize();
        }
        /**
         * Возвращает UI элемент с компонентой MenuUI
         * @return MenuUI
         */
        public MenuUI GetMenuUI()
        {
            return _menuUI;
        }
        /**
         * Призывает нового монстра
         * @return Monster
         */
        public Monster SpawnNewMonster()
        {
            if (_monsterPrefabs.Count > 0)
            {
                int randomIndex = Random.Range(0, _monsterPrefabs.Count);
                GameObject monsterGameObject = Instantiate(
                    _monsterPrefabs[randomIndex], 
                    transform.position, 
                    Quaternion.identity
                );

                Monster monster = monsterGameObject.GetComponent<Monster>();
                Instance.Monster = monster;

                monster.Initialize();
                return monster;
            }
            return null;
        }
        /**
         * Вывести основную информацию об игроке
         */
        public static void PrintCarePlayerInfo()
        {
            NotificationManager.Notify("Основная информация: ", NotificationType.Main);
            string weaponName = Instance.Player.GetWeaponName() == null ? Instance.Player.GetWeaponName() : "нет";
            NotificationManager.Notify("Оружие: " + Instance.Player.GetWeaponName(), NotificationType.Info);

            NotificationManager.Notify("Уровень: " + Instance.Player.Level, NotificationType.Info);

            NotificationManager.Notify("Сила: " + Instance.Player.GetStrength(), NotificationType.Info);
            NotificationManager.Notify("Ловкость: " + Instance.Player.GetAgility(), NotificationType.Info);
            NotificationManager.Notify("Выносливость: " + Instance.Player.GetEndurance(), NotificationType.Info);

            NotificationManager.Notify("Побед: " + Instance._currentCountBattlesVictory, NotificationType.Info);
        }
    }
}