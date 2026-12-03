using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class WeaponFPS : MonoBehaviour
{
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [Header ("InputActions")]
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference reload;
    [SerializeField] InputActionReference switchWeapon1;
    [SerializeField] InputActionReference switchWeapon2;
    [Header("WeaponFiring")]
    [SerializeField] WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;
    [Header"Projectile"]
    [SerializeField] LayerMask impactLayer;
    [SerializeField] ProjectileFPS projectileFPS;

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
        currentAmmo = maganizeSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} / Magazin {currentAmmo}/{magazineSize} " + $" in inventory {ammoInInventory}");

    }

    // Update is called once per frame
    private void Update()
    {
        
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

    }
}
