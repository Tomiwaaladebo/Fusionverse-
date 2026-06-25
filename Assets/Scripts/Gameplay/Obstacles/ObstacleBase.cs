using UnityEngine;
using System;

namespace Fusionverse.Gameplay.Obstacles
{
    public abstract class ObstacleBase : MonoBehaviour
    {
        [Header("Obstacle Settings")]
        public string obstacleId;
        public int requiredMatchesToDestroy = 1;
        
        [Tooltip("If set, requires a specific element (e.g. 'lava') adjacent to it to take damage.")]
        public string requiredAdjacentElement;

        private int currentDamage = 0;

        public event Action<ObstacleBase> OnObstacleDestroyed;

        public virtual void TakeDamage(int amount, string sourceElementId = null)
        {
            // Check if this obstacle has a specific weakness
            if (!string.IsNullOrEmpty(requiredAdjacentElement) && sourceElementId != requiredAdjacentElement)
            {
                Debug.Log($"Obstacle {obstacleId} resisted damage. Requires {requiredAdjacentElement}.");
                return;
            }

            currentDamage += amount;
            UpdateVisuals();

            if (currentDamage >= requiredMatchesToDestroy)
            {
                DestroyObstacle();
            }
        }

        protected virtual void DestroyObstacle()
        {
            Debug.Log($"Obstacle {obstacleId} Destroyed!");
            
            // Spawn standard destruction particles
            Core.VFXManager.Instance?.SpawnVFX("obstacle_destroy", transform.position, Quaternion.identity);
            
            OnObstacleDestroyed?.Invoke(this);
            Destroy(gameObject);
        }

        protected virtual void UpdateVisuals()
        {
            // E.g., crack textures based on damage
            float healthPercent = 1f - ((float)currentDamage / requiredMatchesToDestroy);
            Debug.Log($"Obstacle {obstacleId} Visuals Updated. Health: {healthPercent * 100}%");
        }
    }
}
