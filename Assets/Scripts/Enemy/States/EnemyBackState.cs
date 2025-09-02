using System;
using UnityEngine;

public class EnemyBackState : EnemyState
{
    IBackData data;
    Action changeToChaseState;
    public EnemyBackState(EnemyStateController stateController, CharacterController enemyMotor, EnemyConfig config) : base(stateController, enemyMotor, config)
    {
        changeToChaseState = () => stateController.ChangeState(EnemyStateName.Chase);
    }

    public override void SetData<T>(T data)
    {
        this.data = data as IBackData;
    }

    Vector3 currentDirection;
    Vector3 currentVelocity;
    public override void Enter()
    {
        Debug.Log("BACK ENTER");
        UpdateCurrentMotion();
    }

    void UpdateCurrentMotion()
    {
        data.UpdateCurrentMotion(ref currentDirection, ref currentVelocity, config.moveSpeed, motor.transform.position, data.backRoute[data.backRoute.Count - 1].transform.position);
    }

    public override void Execute()
    {
        if (data.CompleteRouteSegment(motor, currentVelocity, currentDirection, config.junctionDetectDistance,
            data.backRoute[data.backRoute.Count - 1].transform.position, changeToChaseState))
        {
            UpdateBackProgress();
        }
    }

    void UpdateBackProgress()
    {
        data.backRoute.RemoveAt(data.backRoute.Count - 1);
        if (data.backRoute.Count == 0)
        {
            stateController.ChangeState(EnemyStateName.Patrol);
        }
        UpdateCurrentMotion();
    }

    public override void Exit()
    {
        Debug.Log("BACK EXIT");
    }
}