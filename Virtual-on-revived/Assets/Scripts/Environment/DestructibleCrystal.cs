using System.Collections.Generic;
using UnityEngine;
using VirtualOnRevived.Core;

namespace VirtualOnRevived.Environment
{
    public class DestructibleCrystal : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private float maxHealth = 80f;
        [SerializeField] private GameObject crystalMesh;
        [SerializeField] private Collider intactCollider;
        [SerializeField] private Collider stumpCollider;

        [Header("Explosion Mechanics")]
        [SerializeField] private float explosionRadius = 8f;
        [SerializeField] private float explosionDamage = 35f;
        [SerializeField] private float explosionForce = 15f;
        [SerializeField] private LayerMask damageableLayers = ~0;
        [SerializeField] private GameObject explosionVfxPrefab;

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
            if (stumpCollider != null)
            {
                stumpCollider.enabled = false;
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
                ExplodeAndDestroy();
            }
        }

        public void ExplodeAndDestroy()
        {
            EnsureInitialized();
            if (_isDestroyed) return;
            _isDestroyed = true;
            _currentHealth = 0f;

            // Trigger AoE damage
            TriggerAoEExplosion();

            // Disable main mesh and swap colliders
            if (crystalMesh != null) crystalMesh.SetActive(false);
            if (intactCollider != null) intactCollider.enabled = false;
            if (stumpCollider != null) stumpCollider.enabled = true;

            // Spawn VFX
            if (explosionVfxPrefab != null)
            {
                Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
            }
        }

        private void TriggerAoEExplosion()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, damageableLayers);
            HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
            HashSet<Rigidbody> pushedBodies = new HashSet<Rigidbody>();

            foreach (Collider hit in hits)
            {
                if (hit == null || hit.transform.IsChildOf(transform)) continue;

                IDamageable target = hit.GetComponentInParent<IDamageable>();
                if (target != null && !ReferenceEquals(target, this) && damagedTargets.Add(target))
                {
                    target.TakeDamage(explosionDamage);
                }

                // Add physics impulse once per attached dynamic Rigidbody
                Rigidbody body = hit.attachedRigidbody;
                if (body != null && !body.isKinematic && pushedBodies.Add(body))
                {
                    body.AddExplosionForce(explosionForce, transform.position, explosionRadius, 1f, ForceMode.Impulse);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.8f, 0.4f);
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
