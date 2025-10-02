using Lestest.Manager;
using Lestest.Manager.Notification;
using Lestest.Weapon;
using System.Threading;
using UnityEngine;

namespace Lestest.Character.Monster
{
    public abstract class Monster : Character
    {
        private Transform _playerTarget;

        public abstract Weapon.Weapon RewardWeapon { get; }
        [SerializeField] 
        protected int _weaponDamage;

        protected override int _damage { get => _weaponDamage + _strength; }

        /* Имя монстра (Скелет, гоблин и т.п.) */
        [SerializeField]
        protected string _name = "Монстр";

        private TMPro.TextMeshProUGUI _textMeshPro;

        public override void Initialize()
        {
            base.Initialize();
            _playerTarget = GameObject.FindGameObjectWithTag("Player").transform;

            _textMeshPro = GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (_textMeshPro)
            {
                _textMeshPro.SetText(_name);
            }
            else
            {
                Debug.LogError("Error! TextMeshPro на монстре не найден");
            }
        }

        /**
         * Рассчитывает урон атаки по игроку
         * Переопределяется, если есть бонуc
         */
        protected virtual int _GetAttackFullDamage(Player.Player player)
        {
            return _damage;
        }

        /**
         * По умолчанию простая атака.
         * Переопределять, если есть бонус
         */
        public void Attack(Player.Player player)
        {
            if (!_IsAttackingCharacterHit(_agility, player.GetAgility()))
            {
                NotificationManager.Notify("Атака монстра промахнулась!", NotificationType.Monster);
                return;
            }
            NotificationManager.Notify("Атака монстра Попала!", NotificationType.Monster);
            int damage = _GetAttackFullDamage(player);
            // Наносим урон
            player.TakeHit(damage);
        }

        /**
         * Метод для нанесения урона по монстру извне
         */
        public void TakeHit(int damage, int damageWeapon, WeaponDamageType weaponDamageType)
        {
            int fullDamage = _CalculateTakeDamage(damage, damageWeapon, weaponDamageType);
            _TakeDamage(fullDamage);
        }

        /** 
         * Переопределять в потомках
         * Рассчет получения урона
         * damage - урон от стартовых характеристик и бонусов от способностей
         * weaponDamage - Урон от оружия
         * weaponDamageType - Тип урона от оружия
         */
        protected virtual int _CalculateTakeDamage(int damage, int weaponDamage, WeaponDamageType weaponDamageType)
        {
            int fullDamage = damage + weaponDamage;

            NotificationManager.Notify(
                "Игрок наносит " + _name + " " + damage + " урона от характеристик и способностей"
                , NotificationType.Player
                );
            NotificationManager.Notify(
                "Игрок наносит " + _name + " " + weaponDamage + " урона оружием",
                NotificationType.Player
                );

            return fullDamage;
        }

        protected override void Die()
        {
            base.Die();
            NotificationManager.Notify("Монстр умер!", NotificationType.Main);
            GiveReward();
            Destroy(gameObject);
        }

        private void GiveReward()
        {
           GameManager.Instance.RewardWeapon = RewardWeapon;
        }
    }
}
