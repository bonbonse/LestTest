using System.Collections.Generic;
using UnityEngine;

namespace Lestest.Manager.Notification
{
    public class NotificationManager : MonoBehaviour
    {
        private List<GameObject> _notifications = new List<GameObject>();
        [SerializeField]
        private Vector2 _startRectPosition = Vector2.zero;
        [SerializeField]
        private GameObject _notificationPrefab;
        
        public static NotificationManager Instance;
        [SerializeField]
        private GameObject _notificationsUIGameObject;

       [SerializeField]
    private float _rowGap = 50f;
        private void Awake()
        {
            Instance = this;
        }
        public static void Notify(string text, NotificationType notificationType = NotificationType.SimpleMessage)
        {
            foreach (GameObject notification in Instance._notifications)
            {
                // Поднимаем предыдущие сообщения
                RectTransform rectTransform = notification.GetComponent<RectTransform>();
                Vector2 newPosition = rectTransform.anchoredPosition;
                newPosition.y += Instance._rowGap;
                rectTransform.anchoredPosition = newPosition;
            }
            
            // Добавляем новое сообщение
            GameObject newNotification = Instantiate(
                Instance._notificationPrefab,
                Vector3.zero,
                Quaternion.identity,
                Instance._notificationsUIGameObject.transform
                );
            TMPro.TextMeshProUGUI textMeshPro = newNotification.GetComponent<TMPro.TextMeshProUGUI>();

            RectTransform rectTransformNewNotification = newNotification.GetComponent<RectTransform>();
            rectTransformNewNotification.anchoredPosition = Instance._startRectPosition;

            if (textMeshPro)
            {
                textMeshPro.SetText(text);
                Color color = _GetColorText(notificationType);
                textMeshPro.color = color;
            }
            else
            {
                Debug.LogError("TMPro отсутствует у сообщения");
            }

            Instance._notifications.Add(newNotification);
        }
        /**
         * Определяет цвет текста сообщения в зависимости от типа
         */
        private static Color _GetColorText(NotificationType type)
        {
            Color result = Color.white;
            switch (type)
            {
                case NotificationType.Player:
                    result = Color.green; 
                    break;
                case NotificationType.Monster:
                    result = Color.red;
                    break;
                case NotificationType.Main:
                    result = Color.yellow;
                    break;
                case NotificationType.Info:
                    result = Color.blue;
                    break;
                default:
                    result = Color.white;
                    break;
            }
            return result;
        }
    }
}


