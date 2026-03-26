using UnityEngine;
using System.Text;

public class MoveSelector
{
    EnemyMoveAction[] allActions =
    {
        EnemyMoveAction.Forward,
        EnemyMoveAction.Back,
        EnemyMoveAction.Left,
        EnemyMoveAction.Right,
        EnemyMoveAction.Stop
    };

    float LearningRate = 0.1f;//学習率

    float[] DangerTrue = { 0f, 0f, 1f, 1f, 0f };//危険テーブル
    float[] DangerFalse = { 1f, 1f, 1f, 1f, 1f };

    float[] NearWeights = { 0f, 4f, 2f, 2f, 1f };//距離テーブル
    float[] MidWeights = { 1f, 1f, 3f, 3f, 2f };
    float[] FarWeights = { 4f, 0f, 2f, 2f, 1f };

    //記録保存
    EnemyState lastState;
    EnemyMoveAction lastAction;
    bool LastSelect = false;

    public EnemyMoveAction SelectWeighted(EnemyState state)
    {
        float[] finalWeights = GetFinalWeights(state);
        EnemyMoveAction selectedAction = SelectByWeights(finalWeights);

        lastState = state;
        lastAction = selectedAction;
        LastSelect = true;

        return selectedAction;
    }

    public float[] GetFinalWeights(EnemyState state)
    {
        float[] dangerWeights = GetDangerWeights(state);
        float[] distanceWeights = GetDistanceWeights(state);

        float[] finalWeights = new float[allActions.Length];

        for (int i = 0; i < allActions.Length; i++)
        {
            finalWeights[i] = dangerWeights[i] * distanceWeights[i];
        }

        return finalWeights;
    }

    public string GetWeightsLogText(EnemyState state)
    {
        float[] dangerWeights = GetDangerWeights(state);
        float[] distanceWeights = GetDistanceWeights(state);
        float[] finalWeights = GetFinalWeights(state);

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== 重みログ ===");
        sb.AppendLine("行動        Danger  Distance  Final");

        for (int i = 0; i < allActions.Length; i++)
        {
            sb.AppendLine(
                $"{allActions[i],-10} {dangerWeights[i],6:F1} {distanceWeights[i],9:F1} {finalWeights[i],7:F1}"
            );
        }

        return sb.ToString();
    }

    float[] GetDangerWeights(EnemyState state)
    {
        if (state.Danger)
        {
            return DangerTrue;
        }

        return DangerFalse;
    }

    float[] GetDistanceWeights(EnemyState state)
    {
        switch (state.Distance)
        {
            case DistanceState.Near:
                return NearWeights;

            case DistanceState.Mid:
                return MidWeights;

            case DistanceState.Far:
                return FarWeights;

            default:
                return MidWeights;
        }
    }

    EnemyMoveAction SelectByWeights(float[] weights)
    {
        float totalWeight = 0f;

        for (int i = 0; i < weights.Length; i++)
        {
            totalWeight += weights[i];
        }

        if (totalWeight <= 0f)
        {
            return EnemyMoveAction.Stop;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < weights.Length; i++)
        {
            currentWeight += weights[i];

            if (randomValue < currentWeight)
            {
                return allActions[i];
            }
        }

        return EnemyMoveAction.Stop;
    }

    int GetActionIndex(EnemyMoveAction action)
    {
        for(int i = 0; i < allActions.Length; i++)
        {
            if (allActions[i] == action)
            {
                return i;
            }
        }

        return -1;
    }

    void ClampWeights(float[] weights)
    {
        for(int i = 0; i < weights.Length; i++)
        {
            if (weights[i] < 0f)
            {
                weights[i] = 0f;
            }
        }
    }

    public string GetFinalWeightsLogText(EnemyState state)
    {
        float[] finalWeights = GetFinalWeights(state);

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("===== ログ =====");
        sb.AppendLine("行動        重み");

        for (int i = 0; i < allActions.Length; i++)
        {
            sb.AppendLine(
                $"{allActions[i],-10} {finalWeights[i],7:F1}"
            );
        }

        return sb.ToString();
    }

    public EnemyMoveAction[] GetAllActions()
    {
        return allActions;
    }

    public void ApplyReward(float reward)
    {
        if(!LastSelect) return;

        int actionIndex = GetActionIndex(lastAction);
        if(actionIndex < 0) return;

        float[] dangerWeights = GetDangerWeights(lastState);
        float[] distanceWeights = GetDistanceWeights(lastState);

        dangerWeights[actionIndex] += reward * LearningRate;
        distanceWeights[actionIndex] += reward * LearningRate;

        ClampWeights(dangerWeights);
        ClampWeights(distanceWeights);

    }

}