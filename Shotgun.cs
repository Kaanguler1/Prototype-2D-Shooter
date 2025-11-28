
using UnityEngine;

[CreateAssetMenu(menuName = "Guns/Shotgun")]
public class Shotgun : Guns
{
    public int pelletCount = 8;
    public float spreadAngle = 30f;
    public float spreadDistance = 3f;


    public override void LevelUp()
    {

    }
    public  override void Fire( Transform firePoint, Vector3 mouseInput)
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
        SoundManager.Instance.PlaySounds(2);

        RaycastHit hit;
        Vector3 targetPoint;
        float range = 50f;
        Vector3 cleanMousePos = mouseInput; cleanMousePos.z = 0;
        Vector3 cleanFirePos = firePoint.position; cleanFirePos.z = 0;
        Vector3 shootDirection = (cleanMousePos - cleanFirePos).normalized;
        
        for (int i = 0; i < pelletCount; i++)
        {
            float angle = Random.Range(-spreadAngle, spreadAngle);
            Vector3 randomDir = Quaternion.Euler(0, 0, angle) * shootDirection;
            if (Physics.Raycast(firePoint.position, randomDir, out hit, range, hitLayer, QueryTriggerInteraction.Collide))
            {
                var enemy = hit.collider.GetComponent<IEnemy>(); // Veya GetComponentInParent
                var theEnemy = hit.collider.GetComponent<Enemy>();
                if (enemy != null)
                {
                   
                    Projectiles.TriggerHitEnemy(enemy, Player.Instance.playerStats.baseDamage, hit.point,theEnemy);
                }
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = firePoint.position + (shootDirection * range);
            }
            GameObject visualBullet = ObjectPoolManager.Instance.GetLightAmmo();
            visualBullet.transform.position = firePoint.position;
            visualBullet.GetComponent<Projectiles>().SetDirection(randomDir);
        }
       
    }
}
