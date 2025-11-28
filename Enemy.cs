using System;
using System.Collections;
using System.Threading;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Enemy : MonoBehaviour,IEnemy
{
    public static event Action OnEnemyDied;

    [Header("Enemy Stats")]
    private float enemyCurrentHealth = 100f;
    private Vector3 targetPos;
    private float enemySpeed = 3f;
    private float enemyDamage = 10f;

    [Header("Enemy Damage Variables")]
    private bool isTriggered;
    private float timer;
    private float tickRate = 0.5f;

    [Header("Enemy Seperation")]
    private Vector3 seperationVector;
    private float separationCalcTimer;
    private float seperationCalInterval = 0.15f;
    public bool IsShot;
    private Collider[] neighbors = new Collider[10];

    [Header("Sürü (Ayrýlma) Ayarlarý")]
    [SerializeField] private float separationRadius = 1.2f;
    [SerializeField] private float separationForce = 1.5f;  
    [SerializeField] private LayerMask enemyLayer;          
    private void Start()
    {
        EnemySpawner.Instance.SetEnemyStats(enemyCurrentHealth, enemyDamage, enemySpeed);
        separationCalcTimer = UnityEngine.Random.Range(0, 0.2f);
    }
   
    private void Update()
    {
        
        CalculateSeperationVector();
        if (IsShot) return;
        Vector3 directionToPlayer = (Player.Instance.transform.position - transform.position).normalized;
        Vector3 finalDirection = (directionToPlayer + (seperationVector * separationForce)).normalized;
        transform.position += finalDirection * enemySpeed * Time.deltaTime;
        if (!isTriggered) return;
        timer += Time.deltaTime;
        if(timer > tickRate)
        {
            Player.Instance.TakeDamage(enemyDamage);
            timer = 0;
        }
           
    }
    public void TakeDamage(float damage)
    { 
        enemyCurrentHealth -= damage;
        if (enemyCurrentHealth < 0)
        {
            OnEnemyDied?.Invoke();
            Destroy(gameObject);
        }
    }
    private void CalculateSeperationVector()
    {
        separationCalcTimer += Time.deltaTime;

        if (separationCalcTimer >= seperationCalInterval)
        {
            seperationVector = Vector3.zero;
            int count = Physics.OverlapSphereNonAlloc(transform.position, separationRadius, neighbors, enemyLayer);

            for (int i = 0; i < count; i++)
            {
                if (neighbors[i].gameObject != gameObject)
                {
                    Vector3 pushDir = transform.position - neighbors[i].transform.position;
                    float distSqr = pushDir.sqrMagnitude;

                    if (distSqr > 0.01f)
                    {
                        seperationVector += pushDir.normalized / distSqr;
                    }
                }
            }

            separationCalcTimer = 0;
        }
    }
    public void ApplyKnockback(Vector3 direction, float force, float stunDuration)
    {
        // Zaten itiliyorsa tekrar itme veya süreyi yenile (tercih senin)
        StopAllCoroutines();
        StartCoroutine(KnockbackRoutine(direction, force, stunDuration));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force, float stunTime)
    {
        IsShot = true; // Hareket etmesini engelle (Stun)

        float timer = 0;
        // Geri tepme hareketi çok kýsa sürmeli (örn: 0.2 saniye)
        float pushDuration = 0.2f;

        while (timer < pushDuration)
        {
            timer += Time.deltaTime;

            // Basit bir sönümleme (Damping) ile itme gücü azalarak biter
            float currentForce = Mathf.Lerp(force, 0, timer / pushDuration);

            // Düþmaný geriye doðru kaydýr
            transform.position += direction * currentForce * Time.deltaTime;

            yield return null;
        }

        // Ýtme bitti ama sersemletme (Stun) biraz daha sürebilir
        yield return new WaitForSeconds(stunTime - pushDuration);

        IsShot = false; // Tekrar hareket etmeye baþla
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Player.Instance.isDodging) return;
            isTriggered = true;   
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isTriggered = false;
            timer = 0;
        }
        
    }
}
