using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float moveSpreadAngle = 12f;

    private PlayerMove playerMove;

    void Start()
    {
        playerMove = GetComponent<PlayerMove>();
    }
    void Update()
    {
        if (!GameManager.roundActive) return;

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }
    void Shoot()
    {
        Quaternion bulletRotation = firePoint.rotation;

        if (playerMove != null && playerMove.IsMoving)
        {
            float randomAngle = Random.Range(-moveSpreadAngle, moveSpreadAngle);
            bulletRotation = firePoint.rotation * Quaternion.Euler(0f, 0f, randomAngle);
        }

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        bullet.GetComponent<Bullet>().ownerTag = "Player";
    }
}