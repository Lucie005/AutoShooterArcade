using System.Collections;
using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Animation")]
    public Animator animator;

    [Header("Tir de base")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;

    [Header("Stats upgradables")]
    public float bulletSpeed = 20f;
    public int damage = 5;
    public int multiShotCount = 1;       // nombre de balles par tir
    public float multiShotSpread = 0.2f; // écart entre les balles

    private float nextFireTime = 0f;

    private float baseFireRate;
    private float baseBulletSpeed;
    private int baseDamage;
    private int baseMultiShotCount;

    private void Start()
    {
        // Sauvegarde toutes les stats initiales
        baseFireRate = fireRate;
        baseBulletSpeed = bulletSpeed;
        baseDamage = damage;
        baseMultiShotCount = multiShotCount;

        StartCoroutine(ShootCoroutine());
    }

    public void ResetStats()
    {
        // Remet tout à zéro
        fireRate = baseFireRate;
        bulletSpeed = baseBulletSpeed;
        damage = baseDamage;
        multiShotCount = baseMultiShotCount;


    }

    private IEnumerator ShootCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireRate);
            Shoot();
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        if (animator != null)
        {
            // Si le délai est de 0.5s, la vitesse sera x2. Si le délai est 0.1s (avec power up), la vitesse sera x10.
            float vitesseDynamique = 1f / fireRate;

            animator.SetFloat("AnimSpeed", vitesseDynamique);
            animator.SetTrigger("Shoot");
        }

        for (int i = 0; i < multiShotCount; i++)
        {
            // Calcul de l'angle pour l'éventail
            float angle = 0f;
            if (multiShotCount > 1)
            {
                // Écart de 6 degrés entre chaque balle
                float spreadAngle = 6f;
                angle = (i - (multiShotCount - 1) / 2f) * spreadAngle;
            }

            // On applique la rotation sur l'axe Y pour faire pivoter la balle
            Quaternion rotation = firePoint.rotation * Quaternion.Euler(0f, angle, 0f);

            // Toutes les balles partent du même point central, mais avec un angle différent
            GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, rotation);

            // Applique les stats au bullet
            Bullet bullet = bulletGO.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.speed = bulletSpeed;
                bullet.damage = damage;
            }
        }
    }

    // Appelé par le PowerUp quand le joueur le ramasse
    public void ApplyPowerUp(PowerUpType type, float value)
    {
        switch (type)
        {
            case PowerUpType.FireRate:
                // Réduit le délai entre les tirs 
                fireRate = Mathf.Max(0.05f, fireRate - value);
                Debug.Log($"FireRate upgrade ! Nouveau fireRate : {fireRate}");
                break;

            case PowerUpType.BulletSpeed:
                bulletSpeed += value;
                Debug.Log($"BulletSpeed upgrade ! Nouvelle speed : {bulletSpeed}");
                break;

            case PowerUpType.MultiShot:
                multiShotCount += (int)value;
                Debug.Log($"MultiShot upgrade ! Balles par tir : {multiShotCount}");
                break;

            case PowerUpType.Damage:
                damage += (int)value;
                Debug.Log($"Damage upgrade ! Dégâts : {damage}");
                break;
        }
    }
}