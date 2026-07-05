using UnityEngine;

namespace Core.Weapons
{
    [System.Serializable]
    public struct OrbitWeaponLevelData
    {
        public int level;
        public float damage;
        public float rotationSpeed;     // Dönüş hızı
        public float orbitRadius;        // Karakterden uzaklığı (yarıçap)
        public int projectileCount;     // Etrafta dönecek silah sayısı

        [Header("Knockback Settings")]
        public bool hasKnockback;       // Bu seviyede geri itme aktif mi?
        public float knockbackForce;    // Geri itme gücü
    }

    [CreateAssetMenu(fileName = "NewOrbitWeaponData", menuName = "ScriptableObjects/WeaponData/OrbitWeapon")]
    public class OrbitWeaponData : ScriptableObject
    {
        public string weaponName;
        public GameObject projectilePrefab; // Dönecek olan nesnenin görseli/fizik componenti

        [Tooltip("Her seviyenin özelliklerini sırasıyla buraya ekleyin.")]
        public OrbitWeaponLevelData[] levels;

        public OrbitWeaponLevelData GetLevelData(int currentLevel)
        {
            // Level 1 dizide 0. indekse denk gelir
            int index = Mathf.Clamp(currentLevel - 1, 0, levels.Length - 1);
            return levels[index];
        }
    }
}