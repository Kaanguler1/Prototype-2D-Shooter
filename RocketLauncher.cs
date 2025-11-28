using UnityEngine;

[CreateAssetMenu(menuName ="Guns/RocketLauncher")]
public class RocketLauncher : Guns
{

    public override void LevelUp()
    {

    }
    public override void Fire(Transform firePoint, Vector3 mouseInput)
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
        SoundManager.Instance.PlaySounds(3);

        RaycastHit hit;
        Vector3 targetPoint;
        float range = 50f;
        Vector3 cleanMousePos = mouseInput; cleanMousePos.z = 0;
        Vector3 cleanFirePos = firePoint.position; cleanFirePos.z = 0;
        Vector3 shootDirection = (cleanMousePos - cleanFirePos).normalized;
        if (Physics.Raycast(firePoint.position, shootDirection, out hit, range, hitLayer, QueryTriggerInteraction.Collide))
        {
            var enemy = hit.collider.GetComponent<IEnemy>(); // Veya GetComponentInParent
            var theEnemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                
                Projectiles.TriggerHitEnemy(enemy, Player.Instance.playerStats.baseDamage, hit.point, theEnemy);
            }
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = firePoint.position + (shootDirection * range);
        }
        GameObject visualBullet = ObjectPoolManager.Instance.GetLightAmmo();
        visualBullet.transform.position = firePoint.position;
        visualBullet.GetComponent<Projectiles>().SetDirection(shootDirection);
        Collider[] enemiesInExplosion = Physics.OverlapSphere(visualBullet.transform.position, 10f, hitLayer);
        foreach (var enemy in enemiesInExplosion)
        {
            var theEnemy = enemy.GetComponent<Enemy>();
            theEnemy?.TakeDamage(currentDamage);
        }
    }
}
