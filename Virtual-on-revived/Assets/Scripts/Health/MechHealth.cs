using System;
using UnityEngine;
using UnityEngine.Events;
using VirtualOnRevived.Core;

namespace VirtualOnRevived.Health
{
    public class MechHealth : MonoBehaviour, IDamageable
    {
        public float maxHealth = 1000f;
        
        // For code subscribers
        public event Action<float> OnHealthChanged;
        public event Action OnDeath;
        
        // For inspector subscribers (like ModularArmorDetacher)
        public UnityEvent<float> OnDamageTakenRatio;

        private float _currentHealth;
        private bool _hasDied;
        private bool _isInitialized;

        public float CurrentHealth
        {
            get
            {
                EnsureInitialized();
                return _currentHealth;
            }
        }

        public bool IsDestroyed
        {
            get
            {
                EnsureInitialized();
                return _currentHealth <= 0f;
            }
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_isInitialized) return;

            _currentHealth = float.IsNaN(maxHealth) ? 0f : Mathf.Max(0f, maxHealth);
            _hasDied = _currentHealth <= 0f;
            _isInitialized = true;
        }

        public void TakeDamage(float damage)
        {
            EnsureInitialized();
            if (float.IsNaN(damage) || damage <= 0f || _currentHealth <= 0f || float.IsNaN(maxHealth) || maxHealth <= 0f) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - damage);

            float ratio = _currentHealth / maxHealth;
            
            OnHealthChanged?.Invoke(ratio);
            OnDamageTakenRatio?.Invoke(ratio);

            if (_currentHealth <= 0f && !_hasDied)
            {
                _hasDied = true;
                OnDeath?.Invoke();
            }
        }
    }
}
