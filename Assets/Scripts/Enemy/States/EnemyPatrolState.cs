using System;
using UnityEngine;

public class EnemyPatrolState : EnemyState
{
    IPatrolData data;
    Action changeState;
    public EnemyPatrolState(EnemyStateController stateController, CharacterController enemyMotor, EnemyConfig config) : base(stateController, enemyMotor, config)
    {
        changeState = () => stateController.ChangeState(EnemyStateName.Chase);
    }

    public override void SetData<T>(T data)
    {
        this.data = data as IPatrolData;
    }

    Vector3 currentDirection;
    Vector3 currentVelocity;
    public override void Enter()
    {
        data.UpdateCurrentMotion(ref currentDirection, ref currentVelocity, config.moveSpeed, motor.transform.position, data.patrolRoute[data.currentPositionIndex]);
    }

    public override void Execute()
    {
        if (data.CompleteRouteSegment(motor, currentVelocity, currentDirection, config.junctionDetectDistance,
            data.patrolRoute[data.currentPositionIndex], changeState))
        {
            SetNextPositionIndex();
            data.UpdateCurrentMotion(ref currentDirection, ref currentVelocity, config.moveSpeed, motor.transform.position, data.patrolRoute[data.currentPositionIndex]);
        }

    }

    bool forwardIterating = true;
    public void SetNextPositionIndex()
    {
        if (forwardIterating && data.currentPositionIndex == data.patrolRoute.Length - 1)
        {
            forwardIterating = false;
        }
        if (!forwardIterating && data.currentPositionIndex == 0)
        {
            forwardIterating = true;
        }

        if (forwardIterating)
        {
            data.currentPositionIndex++;
        }
        else
        {
            data.currentPositionIndex--;
        }
    }

    public override void Exit()
    {

    }
}
