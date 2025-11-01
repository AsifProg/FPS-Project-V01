using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrollingComponent : MonoBehaviour
{
    [SerializeField] private PatrolPointsContainer PatrolPointsContainer;

    private int _index;

    public PatrolPoint GetFirstPatrolPoint() => PatrolPointsContainer.PatrolPoints[0];
    
    public PatrolPoint OnReachedPatrolPoint()
    {
        _index = (++_index) % PatrolPointsContainer.PatrolPoints.Count;
        return PatrolPointsContainer.PatrolPoints[_index];
    }
    
    
}
