using UnityEngine;

namespace Core.Weapons
{
    public class OrbitProjectile : MonoBehaviour
    {
        private float _damage;
        private bool _canKnockback;
        private float _knockbackForce;

        // Silah yöneticisi tarafından çağrılacak ilk kurulum fonksiyonu
        public void Initialize(float damage, bool canKnockback, float knockbackForce)
        {
            _damage = damage;
            _canKnockback = canKnockback;
            _knockbackForce = knockbackForce;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // MVP kısıtlarına göre düşman tag'ini veya scriptini kontrol ediyoruz
            if (collision.CompareTag("Enemy"))
            {
                // İleride yazacağınız IDamageable arayüzü veya EnemyHealth scripti için altyapı
                collision.GetComponent<EnemyController>().TakeDamage(_damage);
                Debug.Log($"Düşmana {_damage} hasar verildi!");

                if (_canKnockback)
                {
                    // Düşmanın hareket scriptine geri itme uygula
                    Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
                    collision.GetComponent<EnemyController>().ApplyKnockBack();
                    Debug.Log("Düşman geri sektirildi!");
                }
            }
        }
    }
}