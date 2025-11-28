
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu]
public abstract class Guns : ScriptableObject
{
    public string gun_Name;
    [TextArea] public string gun_Description;

    public int baseGunMagazine;
    public float baseFireRate;
    public float baseGunDamage;

    public int weaponLevel = 1;

    public int currentMagazine;
    public int currentInMagazine;
    public float currentDamage;
    public float currentFireRate;
    protected float nextFireTime;

    public LayerMask hitLayer;

    
    public virtual void Initialize()
    {
        currentMagazine = baseGunMagazine;
        currentDamage = baseGunDamage;
        currentFireRate = baseFireRate;
        currentInMagazine = currentMagazine;

        nextFireTime = 0;
    }

    public virtual void LevelUp()
    {
        weaponLevel++;
    }
    public virtual void Fire( Transform firePoint,Vector3 mouseInput) { }

}
