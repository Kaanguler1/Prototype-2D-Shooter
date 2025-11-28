using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public GameObject damagePopupPrefab;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Image playerHealthBar;
    [SerializeField] private Image playerExpBar;
    [SerializeField] private TextMeshProUGUI bulletCounter;
    private float playerScore;

    [SerializeField] private PlayerStats playerStats;

    [SerializeField] private Guns[] guns;
    private void Awake()
    {
        Instance = this;
        Enemy.OnEnemyDied += Enemy_OnEnemyDied;
    }
    private void Update()
    {
        CheckPlayerStats();
    }
    private void CheckPlayerStats()
    {
        var t = Player.Instance.playerCurrentHealth / playerStats.CurrentHealth();
        playerHealthBar.fillAmount = t;
        var f= Player.Instance.currentExperience / Player.Instance.nextLevelExp;
        playerExpBar.fillAmount = f;
        bulletCounter.SetText($"{guns[Player.Instance.WeaponIndexReturner()].currentInMagazine} / {guns[Player.Instance.WeaponIndexReturner()].currentMagazine} ");
    }
    private void Enemy_OnEnemyDied()
    {
        playerScore += 10f;
        scoreText.SetText($"Score: {playerScore}");
        // 1. Önceki animasyonlarý öldür (Eðer çok hýzlý kill gelirse üst üste binmesin)
        scoreText.transform.DOKill();
        scoreText.DOKill(); // Renk animasyonunu da öldür

        // 2. Baþlangýç durumuna resetle (Garanti olsun)
        scoreText.transform.localScale = Vector3.one;
        scoreText.color = Color.white; // Veya senin varsayýlan rengin neyse

        // 3. SCALE (BÜYÜME) ANÝMASYONU
        // Mantýk: Çok hýzlý (0.15sn) büyüsün, biraz sýnýrýný aþsýn (BackOut), sonra yerine dönsün.
        scoreText.transform.DOScale(1.4f, 0.15f)
            .SetEase(Ease.OutBack) // Lastik gibi esneme efekti verir
            .OnComplete(() =>
            {
                // Büyüme bitince normale dön
                scoreText.transform.DOScale(1f, 0.5f);
            });

        // 4. (OPSÝYONEL) RENK ANÝMASYONU
        // Skor artýnca anlýk olarak Altýn Rengi/Kýrmýzý olsun, sonra beyaza dönsün
        scoreText.color = Color.yellow; // Patlama aný rengi
        scoreText.DOColor(Color.white, 0.25f); // Yarým saniyede beyaza dön

    }

    public void SetDamageText(Vector3 enemyPosition,float damage,bool isCritical)
    {
        var damagePopUp = ObjectPoolManager.Instance.GetDamagePopupText();
        damagePopUp.transform.position = enemyPosition;
        var damagePopUpText = damagePopUp.GetComponent<TextMeshPro>();
        damagePopUpText.transform.DOKill();
        damagePopUpText.DOKill();

        float defaultFontSize = 15f;
        damagePopUpText.fontSize = defaultFontSize;
        damagePopUpText.color = Color.white;
        damagePopUpText.alpha = 1f; // Görünürlüðü de resetle
        //StartCoroutine(MoveAndDestroyPopUpText(damagePopUp));
        //Random right Left
        float randomness = Random.Range(-0.5f, 0.5f);
        Vector3 randomVec = new Vector3(randomness, 0, 0);

        if (isCritical)
        {
            damagePopUpText.fontSize *= 1.5f;
            damagePopUpText.color = Color.red;
            damagePopUpText.SetText($"{damage}!");
        }
        else
        {
            damagePopUpText.SetText(damage.ToString());
        }   
        damagePopUpText.transform.localScale = Vector3.zero;
        damagePopUpText.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        float moveDistance = 2f;
        float lifeTime = 1f;
        float targetY = damagePopUp.transform.position.y + moveDistance;
        damagePopUpText.transform.DOMoveY(targetY + moveDistance, lifeTime).SetEase(Ease.OutCirc);

        // C. KAYBOLMA (Fade Out): Ömrünün yarýsýndan sonra þeffaflaþmaya baþla
        damagePopUpText.DOFade(0, lifeTime / 2).SetDelay(lifeTime / 2).OnComplete(() =>
        {
            
            ObjectPoolManager.Instance.ReturnDamagePopupText(damagePopUp);
        });

    }
}
