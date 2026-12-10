using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class WeaponFPS : MonoBehaviour
{
    [SerializeField] Transform cameraOrientation;
    [Header ("InputActions")]
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference reload;
    [SerializeField] InputActionReference switchWeapon1;
    [SerializeField] InputActionReference switchWeapon2;

    [Header("Firing Modes")]
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [SerializeField] WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;

    [Header"Projectile"]
    [SerializeField] LayerMask impactLayer;
    [SerializeField] ProjectileFPS prefabProjectile;

    [Header "Ammo"]
    [SerializeField, Range(25f, 100f)] float weaponRange;
    [SerializeField, Range(1f, 60f)] int magazineSize;
    [SerializeField] int ammoInInventory;
    [SerializeField, Range(1f, 6f)] float reLoadTime;

    int currentAmmo;
    bool isReloading;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} / Magazin {currentAmmo}/{magazineSize} " + $" in inventory {ammoInInventory}");

    }

    // Update is called once per frame
    private void Update()
    {
        if(shoot.action.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    private void OnEnable()
    {
        shoot.action.Enable();
        reload.action.Enable();
        switchWeapon1.action.Enable();
        switchWeapon2.action.Enable();
    }

    private void OnDisable()
    {
        shoot.action.Disable();
        reload.action.Disable();
        switchWeapon1.action.Disable();
        switchWeapon2.action.Disable();
    }

    private void Shoot()
    {
        if (currentAmmo = 0)
        {
            Debug.Log("El cargador está vacío");
            return;
        }
        currentAmmo--;
        if(weaponFiringMode == WeaponFiringMode.RaycastWeapon)
        {
            ShootRaycast();
        }
        else
        {
            Instantiate(prefabProjectile, cameraOrientation.position, cameraOrientation.rotation);
        }
    }

    private void ShootRaycast()
    {
        bool hasImpacted = Physics.Raycast(cameraOrientation.position, cameraOrientation.forward,
            out RaycastHit impact, weaponRange, impactLayer, QueryTriggerInteraction.Ignore);

        if(hasImpacted)
        {
            Debug.Log("No hay ningún impacto registrado");
            return;
        }
        Debug.Log("Impacto Registro");
        Debug.DrawLine(cameraOrientation.position, cameraOrientation.forward * weaponRange, Color.red, 1f);
        if(impact.collider.TryGetComponent(out TargetFPS target))
        {
            target.RegisterHit();
        }


    
    }
}
