
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("Character LevelUp-Upgrade Variables")]
    public GameObject levelUpPanel;
    public GameObject upgradeCard;
    public Transform cardContainer; // Horizontal Layout Group

    [Header("Player Stats")]
    [SerializeField] private PlayerStats playerStats;
    [Header("Guns Stats")]
    [SerializeField] private Guns[] guns;

    public List <UpgradeData> allUpgrades;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Enemy.OnEnemyDied += Enemy_OnEnemyDied;
        foreach (var gun in guns)
        {
            gun.Initialize();
        }

    }
    private void OnEnable()
    {
        Projectiles.OnProjectileHitEnemy += OnProjectileHitEnemy;
    }

    private void OnDisable()
    {
        Projectiles.OnProjectileHitEnemy -= OnProjectileHitEnemy;
    }
    private void OnProjectileHitEnemy(IEnemy enemy, float playerDamage,Vector3 enemyPos,Enemy theEnemy)
    {
        //Önce vuruþun crit controlünü yap.
        float critChance = UnityEngine.Random.Range(0f,1f);
        bool isCritical = playerStats.CurrentHeadshotChance() >= critChance;
        if(isCritical)
        {

            // Crit Atýlýrsa Uygulancak Hasar fonksiyonu
            float damageNumber = playerStats.damageMultiplier * (guns[Player.Instance.WeaponIndexReturner()].currentDamage + playerDamage) ;
            damageNumber = Mathf.Round(damageNumber);
            enemy.TakeDamage(damageNumber);
            UIManager.Instance.SetDamageText(enemyPos,damageNumber,true);
            SoundManager.Instance.PlaySounds(9);
            //Debug.Log($" Þimdiki Hasar : {guns[Player.Instance.WeaponIndexReturner()].CurrentDamage()} Þimdiki  Atýþ Hýzý :{guns[Player.Instance.WeaponIndexReturner()].CurrentFireRate()} Þimdiki Sarjör : {guns[Player.Instance.WeaponIndexReturner()].CurrentMagazine()} ");
        }
        else // Vuruþ critical deðilse uygulanacak hasar
        {
            float damageNumber = guns[Player.Instance.WeaponIndexReturner()].currentDamage + playerDamage;
            damageNumber = Mathf.Round(damageNumber);
            enemy.TakeDamage(damageNumber);
            UIManager.Instance.SetDamageText(enemyPos, damageNumber,false);
            //Debug.Log($" Þimdiki Hasar : {guns[Player.Instance.WeaponIndexReturner()].CurrentDamage()} Þimdiki  Atýþ Hýzý :{guns[Player.Instance.WeaponIndexReturner()].CurrentFireRate()} Þimdiki Sarjör : {guns[Player.Instance.WeaponIndexReturner()].CurrentMagazine()} ");
        }
        if (theEnemy != null)
        {
            // YÖN HESABI: Düþman Pozisyonu - Oyuncu Pozisyonu = Düþmana doðru giden vektör
            Vector3 pushDirection = (theEnemy.transform.position - Player.Instance.transform.position).normalized;
            pushDirection.z = 0; // 2D düzlemde kalmasý için

            // Enemy scriptindeki fonksiyonu çaðýrýyoruz
            // Güç (5f) ve Süre (0.2f) deðerleriyle oynayarak hissiyatý ayarla
            theEnemy.ApplyKnockback(pushDirection, 5f, 0.25f);
            
        }
    }

    private void Enemy_OnEnemyDied()
    {
        Player.Instance.currentExperience += 100f;
        if (Player.Instance.currentExperience > Player.Instance.nextLevelExp)
        {
            Player.Instance.currentExperience -= Player.Instance.nextLevelExp;
            Player.Instance.currentLevel++;
            Player.Instance.nextLevelExp += Player.Instance.currentLevel * Player.Instance.nextLevelExp - (Player.Instance.currentLevel * Player.Instance.nextLevelExp / 3/4);
            SoundManager.Instance.PlaySounds(1);
            OpenLevelUpPanel();
        }
    }
    //Character Level Up 
    private void OpenLevelUpPanel()
    {
        Time.timeScale = 0;
        levelUpPanel.SetActive(true);
        // Önceki Kartlarý Temizle
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }
        //Rastgele 3 kart
        List<UpgradeData> shuffled = new List<UpgradeData>(allUpgrades);
        for (int i = 0; i < shuffled.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, shuffled.Count);
            (shuffled[i], shuffled[rand]) = (shuffled[rand], shuffled[i]);
        }

        // --- ÝLK 3 BENZERSÝZ UPGRADE ---
        for (int i = 0; i < 3; i++)
        {
            var upgrade = shuffled[i];
            var card = Instantiate(upgradeCard, cardContainer);
            card.GetComponent<UpgradeCard>().SetUpgradeData(upgrade);
        }
    }
    public void ClosePanel()
    {
        levelUpPanel.SetActive(false);
        Time.timeScale = 1;
    }
    public void ApplyUpgrade(UpgradeData upgrade)
    {
        switch (upgrade.upgradeType)
        {
            case UpgradeData.UpgradeType.PlayerSpeed:
                playerStats.UpgradeSpeed();
                Debug.Log(playerStats.CurrentSpeed());
                break;
            case UpgradeData.UpgradeType.PlayerHealth:
                playerStats.UpgradeHealth();
                Debug.Log(playerStats.CurrentHealth());
                break;
            case UpgradeData.UpgradeType.PlayerHeadShot:
                playerStats.UpgradeHeadshot();
                Debug.Log(playerStats.CurrentHeadshotChance());
                break;
            case UpgradeData.UpgradeType.PlayerDamage:
                playerStats.UpgradeDamage();
                Debug.Log(playerStats.CurrentDamage());
                 break;
            case UpgradeData.UpgradeType.WeaponUpgrade:
                Debug.Log($"Yükseltilen Silah {upgrade.targetGun.name} + Þimdiki Özellikleri {upgrade.targetGun.baseGunDamage} ");
                upgrade.targetGun.LevelUp();
                Debug.Log(upgrade.targetGun.currentDamage);
                break;

        }
        ClosePanel();
    }
    // Düþmanlarý birbirinden iticek fonksiyon
}
