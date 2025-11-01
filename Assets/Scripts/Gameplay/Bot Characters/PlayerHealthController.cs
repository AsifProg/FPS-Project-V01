using System;
using System.Collections;
using System.Collections.Generic;
using InfimaGames.LowPolyShooterPack;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealthController : HealthController
{
    [SerializeField] private Character _character;
    [SerializeField] private PlayerInput _playerInput;

    [SerializeField] private GameObject[] _objects;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        GameEvents.m_HealthUpdate.Register(ApplyDamage);
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        GameEvents.m_HealthUpdate.Unregister(ApplyDamage);
    }

    public override void ApplyDamage(float damage)
    {
        base.ApplyDamage(damage);
        Debug.Log(m_CurrentHealth);
        Debug.Log($"Enemy Health {m_CurrentHealth}");
        GameEvents.m_UIHealthUpdate.Raise(m_CurrentHealth,m_Health);
    }

    protected override void OnHealthDiminish()
    {
        base.OnHealthDiminish();
        
        _character.enabled = false;
        _playerInput.enabled = false;
        
        GameEvents.PlayerDied.Raise();

        foreach (GameObject gam in _objects)
        {
            gam.SetActive(false);
        }
    }
}
