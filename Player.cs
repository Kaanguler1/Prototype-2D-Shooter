using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Player Movement Variables")]
    private PlayerInput inputactions;
    private Vector3 playerInput;
    private CharacterController characterController;
    private float moveSpeed = 5f;
    private bool isDashing;
    private float dashTimer;
    private float dashTime = 1f;
    private float dashCoolDown = 5f;
    private Vector3 dashDirection;
    private float dashSpeed = 15f;
    public bool isDodging;


    [Header("ClickFire Variables")]
    private float attackTimer;
    private bool canFire;
    [SerializeField] private GameObject ammo;
    [SerializeField] private Transform firePoint;

    [Header("WeaponVariables")]
    [SerializeField] private Guns[] guns;
    string pressedKey;

    [Header("Dash Variables")]
    [SerializeField] private float dasPathDamage = 25f;
    [SerializeField] private float dasPathRadius = 1f;
    [SerializeField] private float dashExplosionDamage = 50f;
    [SerializeField] private float dashExpolosionKnockBackForce = 2f;
    [SerializeField] private LayerMask enemyLayerMask;
    private HashSet<GameObject> enemiesHitInCurrentDash = new HashSet<GameObject>();

    [Header("Player Stats")]
    public PlayerStats playerStats;
    public float playerCurrentHealth;
    public float currentLevel = 1;
    public float currentExperience;
    public float nextLevelExp = 100f;

    [Header("Mouse Input")]
    public Vector3 mouseInput;
    [SerializeField] private GameObject mouseAim;

    public static Player Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
        characterController = GetComponent<CharacterController>();
        inputactions = new PlayerInput();
        mouseAim = Instantiate(mouseAim);
    }
    private void Start()
    {
        playerCurrentHealth = playerStats.CurrentHealth();
    }
    private void OnEnable()
    {
        inputactions.Move.WASD.Enable();
        inputactions.GunPlay.Enable();
        inputactions.Move.Dash.Enable();
        inputactions.GamePlay.Enable();
        inputactions.Move.WASD.performed += PlayerMovement;
        inputactions.Move.WASD.canceled += PlayerMovement;
        inputactions.Move.Dash.performed += HandleDash;
        inputactions.Move.Dash.canceled += HandleDash;
        inputactions.GamePlay.WeaponSwitch.performed += OnSwitchWeapons;
    }
    private void OnDisable()
    {
        inputactions.Move.WASD.performed -= PlayerMovement;
        inputactions.Move.WASD.canceled -= PlayerMovement;
        inputactions.Move.Dash.performed -= HandleDash;
        inputactions.Move.Dash.canceled -= HandleDash;
        inputactions.GamePlay.WeaponSwitch.performed -= OnSwitchWeapons;
    }

    private void OnSwitchWeapons(InputAction.CallbackContext ctx)
    {
        pressedKey = ctx.control.name;
        switch (pressedKey)
        {
            case "1": SelectWeapon(0); break;
            case "2": SelectWeapon(1); break;
            case "3": SelectWeapon(2); break;
            case "4": SelectWeapon(3); break;
        }
    }
    private void SelectWeapon(int index)
    {
        
    }
    public int WeaponIndexReturner()
    {
        int weaponIndex = 0;
        switch (pressedKey)
        {
            case "1": weaponIndex = 0; break;
            case "2": weaponIndex = 1; break;
            case "3": weaponIndex = 2; break;
            case "4": weaponIndex = 3; break;

        }
        return weaponIndex;
    }
    private void HandleDash(InputAction.CallbackContext obj)
    {
        if (inputactions.Move.Dash.IsPressed() && !isDashing && dashCoolDown <= 0)
        {
            isDashing = true;
            dashTimer = dashTime;
            enemiesHitInCurrentDash.Clear();
            SoundManager.Instance.PlaySounds(7);
            // Son hareket yönünü kullan (çok doðal hissettirir)
            dashDirection = playerInput.normalized;
            dashDirection.z = 0;
            if (dashDirection == Vector3.zero)
                dashDirection = firePoint.right; // hiç hareket etmiyorsa ileri dash
        }
    }

    
    private void PlayerMovement(InputAction.CallbackContext obj)
    {
        playerInput = obj.ReadValue<Vector2>();
    }
    private void Update()
    {
        HandleMovement();
        HandleMouseMovement();
        HandleClickFire();
        HandleDashMovement();
    }
    private void HandleMovement()
    {
        if (isDashing) return;
        characterController.Move(playerInput * moveSpeed * Time.deltaTime);
    }
    private void HandleMouseMovement()
    {
        mouseInput = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseInput.z = 0;
        mouseAim.transform.position = mouseInput;
        Vector3 lookDirection = mouseInput - firePoint.transform.position;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);
    }
    private void HandleClickFire()
    {
        attackTimer += Time.deltaTime;
        if (inputactions.GunPlay.ClickFire.IsPressed())
        {
            guns[WeaponIndexReturner()].Fire(firePoint,mouseInput);
            
        }
        
    }
   
    private void HandleDashMovement()
    {
        dashCoolDown -= Time.deltaTime;
        if (!isDashing) return;
        isDodging = true;
        DetectAndDamageEnemiesOnPath();
        
        characterController.Move(dashDirection * dashSpeed * Time.deltaTime);
        guns[WeaponIndexReturner()].currentInMagazine = guns[WeaponIndexReturner()].currentMagazine; 
        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0)
        {
            isDashing = false;
            dashCoolDown = 5f;
            isDodging = false;
            DealExplosionDamage();
        }
            
    }
    private void DetectAndDamageEnemiesOnPath()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, dasPathRadius, enemyLayerMask,QueryTriggerInteraction.Collide);
        foreach (var enemy in enemies)
        {
            if (enemiesHitInCurrentDash.Contains(enemy.gameObject)) continue;

            Enemy theEnemy = enemy.GetComponent<Enemy>();
            theEnemy?.TakeDamage(dasPathDamage);
            UIManager.Instance.SetDamageText(theEnemy.transform.position,dasPathDamage,false);
            enemiesHitInCurrentDash.Add(enemy.gameObject);
        }
    }
    private void DealExplosionDamage()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, dasPathRadius, enemyLayerMask,QueryTriggerInteraction.Collide);
        foreach(var enemy in enemies)
        {
            var theEnemy = enemy.GetComponent<Enemy>();
            theEnemy?.TakeDamage(dashExplosionDamage);
            UIManager.Instance.SetDamageText(theEnemy.transform.position, dashExplosionDamage,false);
            Vector3 pushDir = (enemy.transform.position - transform.position).normalized;
            theEnemy?.ApplyKnockback(pushDir, dashExpolosionKnockBackForce, 0.5f);
        }
    }
    public void TakeDamage(float damage)
    {
        if (isDodging) return; 
        playerCurrentHealth -= damage;
        if (playerCurrentHealth < 0)
        {
            Debug.Log("Oyun Bitti");
            Debug.Log(playerCurrentHealth);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, dasPathRadius); // Yol hasarý alaný

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dasPathRadius); // Patlama alaný
    }
}
