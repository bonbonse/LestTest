using UnityEngine;
using Lestest.Manager.Notification;
using Lestest.Weapon;
using System.Collections.Generic;
using Lestest.Character.Ability;

namespace Lestest.Character.Player
{
    public class Player : Character
    {
        [SerializeField]
        private int _maxStartCharacteristicValue = 3;

        protected Weapon.Weapon _weapon = null;
        // Урон от характеристик
        protected override int _damage { get => _strength; }

        protected int _barbarianLevel = 0;
        protected int _warLevel = 0;
        protected int _robberLevel = 0;

        public int Level { get => _barbarianLevel + _warLevel + _robberLevel; }
        public const int MaxLevel = 3;

        private const int _hpForBarbarianLevel = 6;
        private const int _hpForWarLevel = 5;
        private const int _hpForRobberLevel = 4;

        // Полученные способности
        private List<Ability.Ability> _abilities = new List<Ability.Ability>();

        private void Start()
        {
            Initialize();
        }

        public override void Initialize()
        {
            base.Initialize();
            _abilities.Clear();
            this._weapon = null;
            _InitStartCharacteristics();
            // Обнуляем уровень
            _barbarianLevel = 0;
            _warLevel = 0;
            _robberLevel = 0;
        }

        /** 
         * Возвращает true, если можно повысить уровень
         */
        public bool CanLevelUp()
        {
            return Level < MaxLevel;
        }

        /**
         * Получение урона извне
         */
        public void TakeHit(int damage)
        {
            int absorbedDamage = _UseAbilities(AbilityType.Protection);

            // Защита от отрицательного урона
            int fullDamage = Mathf.Max(damage - absorbedDamage, 0);
            NotificationManager.Notify("Монстр наносит " + fullDamage + " урона", NotificationType.Monster);

            NotificationManager.Notify("Здоровье Героя: " + _currentHealth, NotificationType.Info);
            _TakeDamage(damage);
        }

        public void Attack(Monster.Monster monster)
        {
            if (!_IsAttackingCharacterHit(_agility, monster.GetAgility()))
            {
                NotificationManager.Notify("Атака игрока промахнулась!", NotificationType.Player);
                return;
            }
            NotificationManager.Notify("Атака игрока попала!", NotificationType.Player);
            // Урон от способностей
            int abilityDamage = _UseAbilities(AbilityType.Damage);
            int abilityWeaponDamage = _UseAbilities(AbilityType.WeaponDamage);

            // Наносим урон (не может быть меньше нуля)
            monster.TakeHit(
                Mathf.Max(abilityDamage + _damage, 0),
                Mathf.Max(_weapon.Damage + abilityWeaponDamage, 0), 
                _weapon.DamageType
                );
        }

        /**
         * Рассчитывает дополнительный урон от способностей
         * Способности ищет по определенному типу (Защитное, Атака для оружия, 
         *  Атака для характеристик)
         */
        private int _UseAbilities(AbilityType abilityType)
        {
            int damage = 0;
            foreach (Ability.Ability ability in _abilities)
            {
                if (ability.AbilityType == abilityType)
                {
                    // Активируем способность
                    damage += ability.UseAbility();
                }
            }
            return damage;
        }

        /**
         * Возвращает урон от оружия игрока
         */
        public int GetWeaponDamage()
        {
            return _weapon.Damage;
        }

        private void _InitStartCharacteristics()
        {
            int maxCharacterstic = _maxStartCharacteristicValue + 1;
            this._strength = Random.Range(1, maxCharacterstic);
            this._agility = Random.Range(1, maxCharacterstic);
            this._endurance = Random.Range(1, maxCharacterstic);
        }
        public void AddClass(PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Barbarian:
                    _BarbarianLevelUp();
                    break;
                case PlayerClass.Warrior:
                    _WarLevelUp();
                    break;
                case PlayerClass.Robber:
                    _RobberLevelUp();
                    break;
            }

            // Перерассчитываем максимальное здоровье
            _RecalculateHealthOnLevelChange();
            // Восстанавливаем здоровье до максимума
            this.RestoreHealthToMax();

            if (this._weapon == null)
            {
                // Если нет оружия (случай при старте игры), то даёт классовое
                _SetDefaultWeapon(playerClass);
            }
        }

        /** 
         * Поднимает уровень. Варвар
         */
        private void _BarbarianLevelUp()
        {
            _barbarianLevel++;
            switch (_barbarianLevel)
            {
                case 1:
                    // Способность Ярость
                    _abilities.Add(new Rage());
                    break;
                case 2:
                    // Способность Каменная кожа
                    _abilities.Add(new StoneSkin());
                    break;
                case 3:
                    // Выносливость + 1
                    _endurance += 1;
                    break;
            }
        }
        /** 
         * Поднимает уровень. Вор
         */
        private void _RobberLevelUp()
        {
            _robberLevel++;
            switch (_robberLevel)
            {
                case 1:
                    // Способность скрытая атака
                    _abilities.Add(new HiddenAttack());
                    break;
                case 2:
                    // Ловкость + 1
                    _agility += 1;
                    break;
                case 3:
                    // Способность Яд
                    _abilities.Add(new Poison());
                    break;
            }
        }
        /** 
         * Поднимает уровень. Воин
         */
        private void _WarLevelUp()
        {
            _warLevel++;
            switch (_warLevel)
            {
                case 1:
                    // Способность Порыв к действию
                    _abilities.Add(new ImpulseToAction());
                    break;
                case 2:
                    // Способность Щит
                    _abilities.Add(new Shield());
                    break;
                case 3:
                    // Сила + 1
                    _strength += 1;
                    break;
            }
        }

        /**
         * Перерассчитывает здровоье персонажа
         *  при изменении уровня
         */
        private void _RecalculateHealthOnLevelChange()
        {
            // Рассчитываем здоровье за уровни классов
            int hp = _hpForBarbarianLevel * _barbarianLevel 
                    + _hpForWarLevel * _warLevel 
                    + _hpForRobberLevel * _robberLevel;
            // Прибавка от выносливости
            hp += _endurance;
            // Изменяем максимальное кол-во здоровья
            _maxHealth = hp;
        }

        /**
         * Выдает классовое оружие
         */
        private void _SetDefaultWeapon(PlayerClass playerClass)
        {
            Weapon.Weapon weapon = null;
            switch (playerClass)
            {
                case PlayerClass.Barbarian:
                    weapon = new Bat();
                    break;
                case PlayerClass.Warrior:
                    weapon = new Sword();
                    break;
                case PlayerClass.Robber:
                    weapon = new Dagger();
                    break;

                default:
                    // Невозможный случай - на всякий случай
                    weapon = new Sword();
                    break;
            }
            SetNewWeapon(weapon);
        }
        /**
         * Выдает оружие игроку
         */
        public void SetNewWeapon(Weapon.Weapon weapon)
        {
            this._weapon = weapon;
            NotificationManager.Notify("Выбрано оружие: " + this._weapon.Name);
        }

        /**
         * Возвращает название оружия
         */
        public string GetWeaponName()
        {
            return this._weapon.Name;
        }
    }
}
