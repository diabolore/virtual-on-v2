using UnityEngine;
using VirtualOnRevived.Core;

namespace VirtualOnRevived.Environment
{
    public class DestructibleBuilding : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 500f;
        [SerializeField] private GameObject mainMesh;
        [SerializeField] private Collider foundationCollider;
        [SerializeField] private GameObject debrisPrefab; // Pooled or instantiated debris
        
        private float _currentHealth;
        private bool _isDestroyed;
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
                return _isDestroyed;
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
            _isDestroyed = _currentHealth <= 0f;
            if (foundationCollider != null)
            {
                foundationCollider.enabled = false;
            }
            _isInitialized = true;
        }

        public void TakeDamage(float amount)
        {
            EnsureInitialized();
            if (float.IsNaN(amount) || amount <= 0f || _isDestroyed) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            if (_currentHealth <= 0f)
            {
                DestroyBuilding();
            }
        }

        private void DestroyBuilding()
        {
            _isDestroyed = true;
            _currentHealth = 0f;
            
            if (mainMesh != null) mainMesh.SetActive(false);
            if (foundationCollider != null) foundationCollider.enabled = true;

            if (debrisPrefab != null)
            {
                // Standard practice: spawn debris on a designated "Debris" layer to avoid self-collisions
                Instantiate(debrisPrefab, transform.position, transform.rotation);
                // The ArenaBootstrapper or Unity Physics settings will handle ignoring Debris vs Debris collisions
            }
        }
    }
}
