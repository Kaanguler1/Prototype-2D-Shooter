
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [Header ("Enemy Prefab")]
    private Queue<GameObject> lightAmmoQueue = new Queue<GameObject>();
    private int maxLightAmmoCount = 50;
    [SerializeField] private GameObject lightAmmo;

    [Header("Damage Pop-up Text Prefab")]
    private Queue<GameObject> damagePopupTextQueue = new Queue<GameObject>();
    private int damagePopupTextCount = 100;
    [SerializeField] private GameObject damagePopup;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        CreateLightAmmoPool();
        CreateDamagePopupText();
    }
    //Creating Light Ammo
    private void CreateLightAmmoPool()
    {
        for (int i = 0; i < maxLightAmmoCount; i++)
        {
            GameObject obj = Instantiate(lightAmmo);
            obj.SetActive(false);
            lightAmmoQueue.Enqueue(obj);
        }
    }
    public GameObject GetLightAmmo()
    {
        GameObject obj = lightAmmoQueue.Dequeue();
        obj.SetActive(true);
        return obj;
    }
    public void ReturnLightAmmo(GameObject obj)
    {
        lightAmmoQueue.Enqueue(obj);
        obj.SetActive(false);
        
    }
    //Creating DamagePopup Text
    private void CreateDamagePopupText()
    {
        for (int i = 0; i < damagePopupTextCount; i++)
        {
            GameObject obj = Instantiate(damagePopup);
            obj.SetActive(false);
            damagePopupTextQueue.Enqueue(obj);
        }
    }
    public GameObject GetDamagePopupText()
    {
        GameObject obj = damagePopupTextQueue.Dequeue();
        obj.SetActive(true);
        return obj;
    }
    public void ReturnDamagePopupText(GameObject obj)
    {
        damagePopupTextQueue.Enqueue(obj);
        obj.SetActive(false);
    }
}
