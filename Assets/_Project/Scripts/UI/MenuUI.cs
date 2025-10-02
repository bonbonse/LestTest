using Lestest.Character.Player;
using Lestest.Manager;
using Lestest.Manager.Notification;
using System;
using TMPro;
using UnityEngine;

namespace Lestest.UI
{
    public class MenuUI : MonoBehaviour
    {
        // Singleton
        public static MenuUI Instance { get; private set; }

        [SerializeField]
        private GameObject _classSelection;
        [SerializeField]
        private GameObject _reward;
        [SerializeField]
        private TextMeshProUGUI _rewardTMProBtn;

        // Уведомляем состояния о нажатиях
        public event Action<PlayerClass> OnSelectedClass;
        public event Action<Weapon.Weapon> OnGiveReward;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (!_classSelection || !_reward)
            {
                Debug.LogError("Не заполнен MenuUI");
            }
        }

        /**
         * Нажатие на кнопку с выбором Варвар
         */
        public void BarbarianClick()
        {
            OnSelectedClass?.Invoke(PlayerClass.Barbarian);
            ShowClassSelection(false);
        }
        /**
         * Нажатие на кнопку с выбором Воин
         */
        public void WarClick()
        {
            OnSelectedClass?.Invoke(PlayerClass.Warrior);
            ShowClassSelection(false);
        }
        /**
         * Нажатие на кнопку с выбором Разбойник
         */
        public void RobberClick()
        {
            OnSelectedClass?.Invoke(PlayerClass.Robber);
            ShowClassSelection(false);
        }
        /**
         * Открывает меню
         */
        public void ShowClassSelection(bool show)
        {
            NotificationManager.Notify("Выбор класса!");
            _classSelection.SetActive(show);
        }



        /**
         * Открывает окно с предложением поменять оружие на выпавшее
         */
        public void ShowReward(bool show)
        {
            if (GameManager.Instance.RewardWeapon != null)
            {
                // Меняем текст кнопки
                _rewardTMProBtn.SetText("Заменить оружие на " + GameManager.Instance.RewardWeapon.Name);
            }
            NotificationManager.Notify("Выбор награды!");
            _reward.SetActive(show);
        }

        /** 
         * Нажатие на кнопку Заменить оружие или Не менять оружие
         */
        public void ChangeWeaponClick(bool isWeaponChangeAccepted)
        {
            Weapon.Weapon weapon = isWeaponChangeAccepted
                ? GameManager.Instance.RewardWeapon
                : null;
            OnGiveReward.Invoke(weapon);
        }
        /**
         * Выход из игры
         */
        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
