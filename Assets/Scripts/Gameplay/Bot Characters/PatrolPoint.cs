using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolPoint : MonoBehaviour
{
    [field: SerializeField] public PatrolPoint NextPatrolPoint { get; set; }
    private Transform _transform;
    
    public Transform PatrolPointTransform
    {
        get
        {
            _transform ??= transform;
            return _transform;
        }
    }

    private void Start()
    {
        _transform = transform;
    }
}
