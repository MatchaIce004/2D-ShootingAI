using UnityEngine;
using System.Text;

public class EnemyMoveDebugger : MonoBehaviour
{
    public Information information;
    public EnemyMove enemyMove;
    public Health health;

    MoveSelector moveSelector = new MoveSelector();
    string debugText = ""; 

    EnemyState LastSelectedState;
    bool hasLastSelectedState = false;

    EnemyMoveAction currentSelectedAction;
    bool hasCurrentSelectedAction = false;

    public float autoSelectInterval = 0.5f;
    float autoSelectTimer = 0f;

    public float survivalRewardInterval = 0.5f;
    float survivalRewardTimer = 0f;

    Vector2 ConvertActionToMoveInput(EnemyMoveAction action)
    {
        Vector2 forward = transform.up;
        Vector2 right = transform.right;
        switch (action)
        {
            case EnemyMoveAction.Forward:
                return forward;

            case EnemyMoveAction.Back:
                return -forward;

            case EnemyMoveAction.Left:
                return -right;

            case EnemyMoveAction.Right:
                return right;

            case EnemyMoveAction.Stop:
            default:
                return Vector2.zero;
        }
    }

    void Start()
    {
        if (information == null)
        {
            information = GetComponent<Information>();
        }
        if (enemyMove == null)
        {
            enemyMove = GetComponent<EnemyMove>();
        }
        if (health == null)
        {
            health = GetComponent<Health>();
        }

        if (health != null)
        {
            health.Damaged += HandleDamaged;
        }
    }

    void Update()
    {
        if (information == null) return;

        if (!GameManager.roundActive)
        {
            if (enemyMove != null)
            {
                enemyMove.SetMoveInput(Vector2.zero);
            }
            autoSelectTimer = 0f;
            survivalRewardTimer = 0f;
            return;
        }

        EnemyState state = information.GetEnemyState();

        debugText = moveSelector.GetFinalWeightsLogText(state);

        if (hasCurrentSelectedAction)
        {
            debugText += "\n現在の行動: " + currentSelectedAction;
        }

        autoSelectTimer += Time.deltaTime;
        survivalRewardTimer += Time.deltaTime;

        if (autoSelectTimer >= autoSelectInterval)
        {
            SelectAndApplyAction(state);
            autoSelectTimer = 0f;
        }

        if (survivalRewardTimer >= survivalRewardInterval)
        {
            moveSelector.ApplyReward(+0.1f);
            Debug.Log("自動報酬: 生存 +0.1");
            survivalRewardTimer = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (!hasLastSelectedState) return;
            moveSelector.ApplyReward(+1f);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (!hasLastSelectedState) return;
            moveSelector.ApplyReward(-1f);
        }
    }

    void SelectAndApplyAction(EnemyState state)
    {
        Debug.Log(moveSelector.GetWeightsLogText(state));

        EnemyMoveAction selectedAction = moveSelector.SelectWeighted(state);

        LastSelectedState = state;
        hasLastSelectedState = true;

        currentSelectedAction = selectedAction;
        hasCurrentSelectedAction = true;

        if (enemyMove != null)
        {
            Vector2 moveInput = ConvertActionToMoveInput(selectedAction);
            enemyMove.SetMoveInput(moveInput);
        }

        Debug.Log("選択: " + selectedAction);
    }
    
    void SampleCurrentState(int count)
    {
        EnemyState state = information.GetEnemyState();

        int forwardCount = 0;
        int backCount = 0;
        int leftCount = 0;
        int rightCount = 0;
        int stopCount = 0;

        for (int i = 0; i < count; i++)
        {
            EnemyMoveAction action = moveSelector.SelectWeighted(state);

            switch (action)
            {
                case EnemyMoveAction.Forward:
                    forwardCount++;
                    break;

                case EnemyMoveAction.Back:
                    backCount++;
                    break;

                case EnemyMoveAction.Left:
                    leftCount++;
                    break;

                case EnemyMoveAction.Right:
                    rightCount++;
                    break;

                case EnemyMoveAction.Stop:
                    stopCount++;
                    break;
            }
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("---- サンプリング結果 ----");
        sb.AppendLine("試行回数: " + count);
        sb.AppendLine("状態: Distance=" + state.Distance + " Danger=" + state.Danger + " Fire=" + state.FireState);
        sb.AppendLine("Forward: " + forwardCount);
        sb.AppendLine("Back   : " + backCount);
        sb.AppendLine("Left   : " + leftCount);
        sb.AppendLine("Right  : " + rightCount);
        sb.AppendLine("Stop   : " + stopCount);

        Debug.Log(sb.ToString());
    }

    void OnDestroy()
    {
        if (health != null)
        {
            health.Damaged -= HandleDamaged;
        }
    }

    void HandleDamaged(int damage)
    {
        moveSelector.ApplyReward(-1f);
        Debug.Log("自動報酬: 被弾 -1");
    }

    void OnGUI()
    {
        if (information == null) return;

        EnemyState state = information.GetEnemyState();
        float[] finalWeights = moveSelector.GetFinalWeights(state);
        EnemyMoveAction[] actions = moveSelector.GetAllActions();

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.alignment = TextAnchor.UpperLeft;

        float x = 20f;
        float y = 20f;
        float lineHeight = 24f;

        // タイトル
        GUI.Label(new Rect(x, y, 300f, lineHeight), "===== ログ =====", style);

        // ヘッダ
        GUI.Label(new Rect(x, y + lineHeight, 140f, lineHeight), "行動", style);
        GUI.Label(new Rect(x + 140f, y + lineHeight, 100f, lineHeight), "重み", style);

        // 各行
        for (int i = 0; i < actions.Length; i++)
        {
            float rowY = y + lineHeight * (i + 2);

            GUI.Label(new Rect(x, rowY, 140f, lineHeight), actions[i].ToString(), style);
            GUI.Label(new Rect(x + 140f, rowY, 100f, lineHeight), finalWeights[i].ToString("F1"), style);
        }

        // 現在の行動
        if (hasCurrentSelectedAction)
        {
            float actionY = y + lineHeight * (actions.Length + 2);
            GUI.Label(new Rect(x, actionY, 400f, lineHeight), "現在の行動: " + currentSelectedAction, style);
        }
    }
}