//未使用

using System.Collections.Generic;

public class MoveBehaviorTree
{
    public List<EnemyMoveAction> GetCandidates(EnemyState state)
    {
        List<EnemyMoveAction> candidates = new List<EnemyMoveAction>();

        // 最優先ルール：危険弾があるとき
        if (state.Danger)
        {
            candidates.Add(EnemyMoveAction.Left);
            candidates.Add(EnemyMoveAction.Right);
            return candidates;
        }

        // 通常時ルール
        switch (state.Distance)
        {
            case DistanceState.Near:
                candidates.Add(EnemyMoveAction.Back);
                candidates.Add(EnemyMoveAction.Left);
                candidates.Add(EnemyMoveAction.Right);
                break;

            case DistanceState.Mid:
                candidates.Add(EnemyMoveAction.Left);
                candidates.Add(EnemyMoveAction.Right);
                candidates.Add(EnemyMoveAction.Forward);
                candidates.Add(EnemyMoveAction.Stop);
                break;

            case DistanceState.Far:
                candidates.Add(EnemyMoveAction.Forward);
                //candidates.Add(EnemyMoveAction.Left);
                //candidates.Add(EnemyMoveAction.Right);
                break;
        }

        // 念のため空リスト防止
        if (candidates.Count == 0)
        {
            candidates.Add(EnemyMoveAction.Stop);
        }

        return candidates;
    }
}