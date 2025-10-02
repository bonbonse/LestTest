using Lestest.Manager.Notification;
using Lestest.Weapon;
using UnityEngine;

namespace Lestest.Character
{
    public abstract class Character : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] protected int _maxHealth;

        [SerializeField] protected int _strength;
        [SerializeField] protected int _agility;
        [SerializeField] protected int _endurance;
        protected abstract int _damage { get; }

        protected int _currentHealth;
        protected bool _isDead = false;

        public virtual void Initialize()
        {
            RestoreHealthToMax();
        }
        /**
         * Восстановить все жизни
         */
        public void RestoreHealthToMax()
        {
            _currentHealth = _maxHealth;
            _isDead = false;
        }


        /** 
         * Получения полного урона
         */
        protected void _TakeDamage(int fullDamage)
        {
            _currentHealth -= fullDamage;
            if (_currentHealth <= 0)
            {
                Die();
            }
        }

        /**
         * Возвращает ловкость
         */
        public int GetAgility()
        {
            return _agility;
        }
        /**
         * Возвращает силу
         */
        public int GetStrength()
        {
            return _strength;
        }
        /**
         * Возвращает силу
         */
        public int GetEndurance()
        {
            return _endurance;
        }


        protected virtual void Die()
        {
            _isDead = true;
        }

        /**
         * Рассчет попадания/уклонения
         * Возвращает true, если атакающий попал
         * берётся случайное число от единицы до суммы
         *   ловкости атакующего и цели. Если это число меньше 
         *   или равно ловкости цели - атака промахнулась.
         */
        protected bool _IsAttackingCharacterHit(int attackingAgility, int protectionAgility)
        {
            int attackingChance = Random.Range(0, attackingAgility + 1);
            int protectionChance = Random.Range(0, protectionAgility + 1);
            NotificationManager.Notify(
                    "Шансы попадания: Аттакующий = " 
                        + attackingChance
                        + " Защищающийся = " + protectionChance,
                    NotificationType.Info
                );
            return attackingChance > protectionChance;
        }

        public bool IsDead => _isDead;
        public int CurrentHealth => _currentHealth;
    }
}
