using System;
using UnityEngine;

public class EnemyBackState : EnemyState
{
    IBackData data;
    Action changeState;
    public EnemyBackState(EnemyStateController stateController, CharacterController enemyMotor, EnemyConfig config) : base(stateController, enemyMotor, config)
    {
        changeState = () => stateController.ChangeState(EnemyStateName.Chase);
    }

    public override void SetData<T>(T data)
    {
        this.data = data as IBackData;
    }

    Vector3 currentDirection;
    Vector3 currentVelocity;
    public override void Enter()
    {
        data.UpdateCurrentMotion(ref currentDirection, ref currentVelocity, config.moveSpeed, motor.transform.position, data.backRoute[data.backRoute.Count - 1].transform.position);
    }

    public override void Execute()
    {
        if (data.CompleteRouteSegment(motor, currentVelocity, currentDirection, config.junctionDetectDistance,
            data.backRoute[data.backRoute.Count - 1].transform.position, changeState))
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
        data.UpdateCurrentMotion(ref currentDirection, ref currentVelocity, config.moveSpeed, motor.transform.position, data.backRoute[data.backRoute.Count - 1].transform.position);
    }

    public override void Exit()
    {

    }
}