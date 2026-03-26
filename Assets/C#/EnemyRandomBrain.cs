using UnityEngine;

public class EnemyRandomBrain : MonoBehaviour
{
    public float changeInterval = 2f;

    private float timer;
    private EnemyMove mover;

    void Start()
    {
        mover = GetComponent<EnemyMove>();
        SetRandomDirection();
    }

    void Update()
    {
        if (!GameManager.roundActive)
        {
            mover.SetMoveInput(Vector2.zero);
            return;
        }

        timer += Time.deltaTime;

        if (timer >= changeInterval)
        {
            SetRandomDirection();
            timer = 0f;
        }
    }

    void SetRandomDirection()
    {
        int rand = Random.Range(0, 4);
        Vector2 dir = Vector2.zero;

        switch (rand)
        {
            case 0: dir = Vector2.up; break;
            case 1: dir = Vector2.down; break;
            case 2: dir = Vector2.left; break;
            case 3: dir = Vector2.right; break;
        }

        mover.SetMoveInput(dir);
    }
}