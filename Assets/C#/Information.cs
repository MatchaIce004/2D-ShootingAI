using UnityEngine;

public class Information : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Shoot Cooldown")]
    public float shootCooldown = 1.5f;

    [Header("Distance Settings")]
    public float nearDistance = 3f;
    public float farDistance = 8f;

    [Header("Bullet Danger Check")]
    public float bulletCheckRadius = 6f;
    public float bulletDangerDot = 0.8f;

    [Header("Debug View")]
    public bool showDebugText = true;

    public float DistanceToPlayer { get; private set; } //敵とプレイヤーの距離
    public DistanceState CurrentDistanceState { get; private set; } //3段階分けenum

    public bool CanShoot { get; private set; } //打てるか打てないか
    public float CooldownRemaining { get; private set; } //あと何秒で撃てるか
    public FireState CurrentFireState { get; private set; } //enum版

    public bool IsPlayerBulletThreatening { get; private set; } //危険な弾があるか

    void Start()
    {
        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null)
            {
                player = obj.transform;
            }
        }

        CooldownRemaining = 0f;
        CanShoot = true;
    }

    void Update()
    {
        UpdateDistanceToPlayer();
        UpdateDistanceState();

        UpdateShootCooldown();
        UpdateFireState();

        UpdateBulletThreat();
    }

    void UpdateDistanceToPlayer()
    {
        if (player == null)
        {
            DistanceToPlayer = Mathf.Infinity;
            return;
        }

        DistanceToPlayer = Vector2.Distance(transform.position, player.position);
    }

    void UpdateDistanceState()
    {
        if (DistanceToPlayer <= nearDistance)
        {
            CurrentDistanceState = DistanceState.Near;
        }
        else if (DistanceToPlayer >= farDistance)
        {
            CurrentDistanceState = DistanceState.Far;
        }
        else
        {
            CurrentDistanceState = DistanceState.Mid;
        }
    }

    void UpdateShootCooldown()
    {
        if (CooldownRemaining > 0f)
        {
            CooldownRemaining -= Time.deltaTime;
            if (CooldownRemaining < 0f)
            {
                CooldownRemaining = 0f;
            }
        }

        CanShoot = CooldownRemaining <= 0f;
    }

    void UpdateFireState()
    {
        if (CanShoot)
        {
            CurrentFireState = FireState.Ready;
        }
        else
        {
            CurrentFireState = FireState.Cooldown;
        }
    }

    void UpdateBulletThreat()
    {
        IsPlayerBulletThreatening = false;

        Bullet[] bullets = FindObjectsOfType<Bullet>();

        foreach (Bullet bullet in bullets)
        {
            if (bullet == null) continue;
            if (bullet.ownerTag != "Player") continue;

            Vector2 toEnemy = (Vector2)transform.position - (Vector2)bullet.transform.position;
            float distance = toEnemy.magnitude;

            if (distance > bulletCheckRadius) continue;

            Vector2 bulletDir = bullet.transform.up.normalized;
            Vector2 toEnemyDir = toEnemy.normalized;

            float dot = Vector2.Dot(bulletDir, toEnemyDir);

            if (dot >= bulletDangerDot)
            {
                IsPlayerBulletThreatening = true;
                return;
            }
        }
    }

    public void ConsumeShotCooldown()
    {
        CooldownRemaining = shootCooldown;
        CanShoot = false;
    }

    public EnemyState GetEnemyState()
    {
        return new EnemyState(
            CurrentDistanceState,
            IsPlayerBulletThreatening,
            CurrentFireState
        );
    }

    void OnGUI()
    {
        if (!showDebugText) return;

        string text =
            $"距離: {DistanceToPlayer:F2}\n" +
            $"距離状態: {CurrentDistanceState}\n" +
            $"射撃可能か: {CanShoot}\n" +
            $"射撃状態: {CurrentFireState}\n" +
            $"クールダウン: {CooldownRemaining:F2}\n" +
            $"弾の危険性: {IsPlayerBulletThreatening}";

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.alignment = TextAnchor.UpperRight;

        float width = 320f;
        float height = 220f;
        float x = Screen.width - width - 20f;
        float y = 20f;

        GUI.Label(new Rect(x, y, width, height), text, style);
    }
}