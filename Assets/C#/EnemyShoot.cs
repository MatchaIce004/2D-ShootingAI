using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;
    public Information info;

    void Start()
    {
        if (info == null)
        {
            info = GetComponent<Information>();
        }   
    }

    void Update()
    {
        if (!GameManager.roundActive) return;
        if (info == null) return;
        if (info.player == null) return;

        LookAtPlayer();

        if (info.CanShoot)
        {
            Shoot();
            info.ConsumeShotCooldown();
        }
    }

    void LookAtPlayer()
    {
        Vector2 dir = info.player.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0,0,angle - 90f);
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Bullet>().ownerTag = "Enemy";
    }
}