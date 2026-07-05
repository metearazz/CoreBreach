using System.Collections.Generic;
using UnityEngine;

namespace Core.Weapons
{
    public class OrbitWeaponController : MonoBehaviour
    {
        [SerializeField] private OrbitWeaponData weaponData;
        [SerializeField] private int currentLevel = 1;

        private List<GameObject> _spawnedProjectiles = new List<GameObject>();
        private OrbitWeaponLevelData _currentSpecs;
        private float _currentAngle;

        private void Start()
        {
            UpdateWeaponSpecs();
        }

        private void Update()
        {
            // Zamanla açıyı artırarak dönme hareketini sağlıyoruz
            _currentAngle += _currentSpecs.rotationSpeed * Time.deltaTime;

            // Eğer açı 360 dereceyi geçerse sıfırla (Taşmayı önlemek için)
            if (_currentAngle >= 360f) _currentAngle -= 360f;

            PositionProjectiles();
        }

        // Mevcut levele göre silahları silip yeniden oluşturan fonksiyon
        public void UpdateWeaponSpecs()
        {
            _currentSpecs = weaponData.GetLevelData(currentLevel);

            // Eski silahları temizle (MVP için basit Destroy, ileride Object Pool'a taşınabilir)
            foreach (var proj in _spawnedProjectiles)
            {
                Destroy(proj);
            }
            _spawnedProjectiles.Clear();

            // Yeni seviyedeki miktar kadar silah oluştur
            for (int i = 0; i < _currentSpecs.projectileCount; i++)
            {
                GameObject newProj = Instantiate(weaponData.projectilePrefab, transform);

                // Silahın kendi scriptine hasar ve sektirme verilerini gönderiyoruz
                if (newProj.TryGetComponent<OrbitProjectile>(out var orbitProj))
                {
                    orbitProj.Initialize(_currentSpecs.damage, _currentSpecs.hasKnockback, _currentSpecs.knockbackForce);
                }

                _spawnedProjectiles.Add(newProj);
            }

            // Silahları ilk kez konumlandır
            PositionProjectiles();
        }

        // Eşit açılarla matematiksel (Trigonometrik) olarak konumlandırma
        private void PositionProjectiles()
        {
            int count = _spawnedProjectiles.Count;
            if (count == 0) return;

            // Her bir silah arasındaki sabit açıyı bul (Örn: 3 silah için 120 derece)
            float angleStep = 360f / count;

            for (int i = 0; i < count; i++)
            {
                // Her silahın kendine ait güncel açısı
                float finalAngle = _currentAngle + (i * angleStep);

                // Dereceyi Radyana çeviriyoruz (Mathf.Sin ve Cos radyan bekler)
                float radian = finalAngle * Mathf.Deg2Rad;

                // Karakterin (transform.position) etrafında X ve Y koordinatlarını hesaplama
                float x = Mathf.Cos(radian) * _currentSpecs.orbitRadius;
                float y = Mathf.Sin(radian) * _currentSpecs.orbitRadius;

                // Silahı yeni pozisyonuna taşı (Karaktere göre lokal pozisyon)
                _spawnedProjectiles[i].transform.localPosition = new Vector3(x, y, 0);
            }
        }

        // Test amaçlı: Level atlatmak için dışarıdan çağrılabilir fonksiyon
        public void LevelUp()
        {
            currentLevel++;
            UpdateWeaponSpecs();
            Debug.Log($"Silah Level {currentLevel} oldu!");
        }
    }
}