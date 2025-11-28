using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName =("Guns/Pistol"))]
public class PistolGun : Guns
{
    public float damageGrowth = 0.15f;
    public float fireRateGrowth = 0.10f;
    public int magazineGrowth = 2;

    [Header("Ricochet Settings")]
    public float bounceRange = 10f; // Sekme menzili
    public override void LevelUp()
    {
        weaponLevel++;

        currentDamage += baseGunDamage * damageGrowth;
        currentFireRate -= currentFireRate * fireRateGrowth;
        currentMagazine += magazineGrowth;
    }

    public override void Fire( Transform firePoint, Vector3 mouseInput)
    {
        if (Time.time < nextFireTime) return;

        if (currentInMagazine <= 0)
        {
            nextFireTime = Time.time + 0.2f;
            SoundManager.Instance.PlaySounds(4);
            return;
        }

        nextFireTime = Time.time + currentFireRate;
        currentInMagazine--;
        SoundManager.Instance.PlaySounds(0);

        // --- HEDEFLEME ---
        Vector3 cleanMousePos = mouseInput; cleanMousePos.z = 0;
        Vector3 cleanFirePos = firePoint.position; cleanFirePos.z = 0;
        Vector3 shootDirection = (cleanMousePos - cleanFirePos).normalized;

        // Kaç kere sekecek? (Level kontrolü)
        int maxBounces = 0;
        if (weaponLevel >= 1) maxBounces = 1;
        if (weaponLevel >= 2) maxBounces = 2;

        // Vurulanlarý kaydet ki mermi ayný adama geri dönmesin (Ping-Pong olmasýn)
        HashSet<Transform> hitEnemies = new HashSet<Transform>();

        // ÝLK ATIÞI BAÞLAT
        ShootRayRecursive(firePoint.position, shootDirection, maxBounces, hitEnemies);
    }

    // RECURSIVE (Kendi kendini çaðýran) FONKSÝYON
    private void ShootRayRecursive(Vector3 startPos, Vector3 direction, int bouncesLeft, HashSet<Transform> ignoreList)
    {
        RaycastHit hit;
        float range = 50f;

        // 1. Raycast At
        if (Physics.Raycast(startPos, direction, out hit, range, hitLayer))
        {
            // --- HASAR VERME ---
            var enemy = hit.collider.GetComponent<IEnemy>();
            var enemyScript = hit.collider.GetComponent<Enemy>();

            if (enemy != null)
            {
                // Hasarý iþle
                Projectiles.TriggerHitEnemy(enemy, Player.Instance.playerStats.baseDamage, hit.point, enemyScript);

                // Listeye ekle ki tekrar buna sekmeyelim
                ignoreList.Add(hit.transform);
            }

            // --- GÖRSEL MERMÝ OLUÞTUR (A'dan B'ye) ---
            SpawnVisualBullet(startPos, direction);

            // --- SEKME MANTIÐI ---
            if (bouncesLeft > 0 && enemy != null)
            {
                // En yakýn yeni düþmaný bul
                Transform nextTarget = FindNearestEnemy(hit.point, ignoreList);

                if (nextTarget != null)
                {
                    // Yeni yönü hesapla (Vurulan yerden yeni düþmana)
                    Vector3 newDirection = (nextTarget.position - hit.point).normalized;
                    newDirection.z = 0;

                    // Fonksiyonu tekrar çaðýr (BouncesLeft'i 1 azalt)
                    ShootRayRecursive(hit.point, newDirection, bouncesLeft - 1, ignoreList);
                }
            }
        }
        else
        {
            // Boþa sýktýysak sadece görsel mermi gitsin
            SpawnVisualBullet(startPos, direction);
        }
    }

    private void SpawnVisualBullet(Vector3 pos, Vector3 dir)
    {
        GameObject visualBullet = ObjectPoolManager.Instance.GetLightAmmo();
        visualBullet.transform.position = pos;
        visualBullet.GetComponent<Projectiles>().SetDirection(dir);
    }

    private Transform FindNearestEnemy(Vector3 center, HashSet<Transform> ignoreList)
    {
        Collider[] hits = Physics.OverlapSphere(center, bounceRange, hitLayer);
        Transform bestTarget = null;
        float closestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            // Zaten vurduklarýmýzý veya kendimizi pas geç
            if (ignoreList.Contains(hit.transform)) continue;
            if (hit.GetComponent<IEnemy>() == null) continue;

            float dist = Vector3.SqrMagnitude(hit.transform.position - center);
            if (dist < closestDist)
            {
                closestDist = dist;
                bestTarget = hit.transform;
            }
        }
        return bestTarget;
    }
}


