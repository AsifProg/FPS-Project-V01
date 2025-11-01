using System;
using Ilumisoft.RadarSystem;
using UnityEngine;

public enum AgentState
{
    Idle,
    Patrolling,
    Suspicious,
    Chasing,
    Attack,
    Dead
}

public class NavigationAgent : MonoBehaviour
{
    [SerializeField] private NavigationAgentMovement m_NavigationAgentMovement;
    [SerializeField] protected BotAnimatorController m_AnimatorController;
    [SerializeField] protected BotLook m_BotLook;
    [SerializeField] private BotTriggerController m_BotTriggerController;
    [SerializeField] private Transform m_Transform;
    [SerializeField] private HealthController m_HealthController;
    [SerializeField] private PatrollingComponent _patrollingComponent;

    private Locatable _locatable;
    
    private Target _target;

    [SerializeField] private bool _drawGizmo = false;
    [SerializeField] private float _alertRadius = 10f;
    
    protected Transform m_Target;
    private Transform m_PlayerController;
    private GameObject _defaultPositionTransform;

    private AgentState m_State;
    private AgentState m_PreviousState;

    private Action<AgentState> m_AgentStateChange;

    private void Start()
    {
        Init();
        
        m_BotTriggerController.Init(OnObjectEnterRange, OnObjectExitRange);
        GoToDefaultState(false);
        m_AgentStateChange += OnStateChange;
        _defaultPositionTransform = new GameObject
        {
            transform =
            {
                position = m_Transform.position
            }
        };
        
        if (m_HealthController == null)
            return;

        m_HealthController.Initialize(Die, null, GetDamage);
        GameEvents.EnemySpawned.Raise();
    }

    private void OnEnable()
    {
        GameEvents.PlayerDied.Register(OnPlayerDied);
    }

    private void OnDisable()
    {
        GameEvents.PlayerDied.UnRegister(OnPlayerDied);
    }

    private void OnPlayerDied()
    {
        m_Target = null;
        GoToDefaultState(true);
    }
    
    protected virtual void Init()
    {
        m_NavigationAgentMovement ??= GetComponent<NavigationAgentMovement>();
        m_AnimatorController ??= GetComponent<BotAnimatorController>();
        m_BotLook ??= GetComponent<BotLook>();
        m_BotTriggerController ??= GetComponent<BotTriggerController>();
        m_HealthController ??= GetComponent<HealthController>();
        _patrollingComponent ??= GetComponent<PatrollingComponent>();
        _target = GetComponent<Target>();

        _locatable = GetComponent<Locatable>();
        m_Transform ??= transform;
    }

    private void GoToDefaultState(bool isReset)
    {
        if (m_State == AgentState.Dead)
            return;
        
        if (_patrollingComponent != null)
        {
            ChangeState(AgentState.Patrolling);
            WalkTo(_patrollingComponent.GetFirstPatrolPoint().PatrolPointTransform);
        }
        else
        {
            if (!isReset)
            {
                ChangeState(AgentState.Idle);
            }
            else
            {
                WalkTo(_defaultPositionTransform.transform);
            }
        }
    }

    public void WalkTo(Transform target)
    {
        if (m_Target != null)
            return;
        
        m_NavigationAgentMovement.SetNavigationTowards(target, MovementMode.Walk, OnReachedAfterWalk,
            OnStartWalkingToTarget);
    }

    private void OnStartWalkingToTarget()
    {
        m_AnimatorController.SetWalkPose();
    }
    
    private void OnReachedAfterWalk()
    {
        if (m_Target != null || m_State != AgentState.Idle || m_State != AgentState.Patrolling)
            return;
        
        if (m_State == AgentState.Idle)
        {
            m_NavigationAgentMovement.StopMovement(true);
            m_AnimatorController.SetIdle();
        }
        else if(m_State == AgentState.Patrolling)
        {
            WalkTo(_patrollingComponent.OnReachedPatrolPoint().PatrolPointTransform);
        }
    }

    private void OnDrawGizmos()
    {
        if (!_drawGizmo)
            return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, _alertRadius);
    }

    protected virtual void GetDamage()
    {
        Debug.LogError("On Damage");
        m_AnimatorController.SetDamagePose();
        m_BotTriggerController.ExtendLookRange();
    }

    protected virtual void Die()
    {
        ChangeState(AgentState.Dead);
        
    }
    
    private void Update()
    {
        StatesEngine();
    }

    protected void LookTowards(Transform target)
    {
        Vector3 v = m_Transform.eulerAngles;
        m_Transform.LookAt(target);
        v.y = m_Transform.eulerAngles.y;

        m_Transform.eulerAngles = v;
    }
    
    private void StatesEngine()
    {
        switch (m_State)
        {
            case AgentState.Suspicious:
                SuspiciousState();
                break;
            
            case AgentState.Attack:
                AttackState();
                break;
        }
    }

    public virtual void SuspiciousState()
    {
        CheckCurrentTarget();
    }

    public virtual void AttackState()
    {
        LookTowards(m_Target);
    }

    private void ChangeState(AgentState agentState)
    {
        if(m_State is AgentState.Dead)
            return;
        
        m_PreviousState = m_State;
        m_State = agentState;
        m_AgentStateChange?.Invoke(agentState);
    }

    private void OnSwitchToPatrolling()
    {
        WalkTo(_patrollingComponent.GetFirstPatrolPoint().PatrolPointTransform);
    }
    
    private void OnStateChange(AgentState state)
    {
        switch (state)
        {
            case AgentState.Patrolling:
                OnSwitchToPatrolling();
                break;
            
            case AgentState.Chasing:
                OnSwitchToChase();
                break;
            
            case AgentState.Attack:
                OnSwitchToAttack();
                break;
            
            case AgentState.Dead:
                OnSwitchToDie();
                break;
        }
    }

    protected virtual void OnSwitchToDie()
    {
        m_AnimatorController.SetIdle();
        m_NavigationAgentMovement.StopMovement(true);
        m_AnimatorController.DiePose();
        m_BotTriggerController.SeizeTracking();
        
        GameEvents.EnemyKilled.Raise();
        _locatable.UnRegister();
        _target.UnRegister();
    }

    protected virtual void OnSwitchToChase()
    {
        m_NavigationAgentMovement.StopMovement(true);
        m_NavigationAgentMovement.SetNavigationTowards(m_Target.transform, MovementMode.Run,
            OnAttackDistanceReach,
            OnStartChase);
        
        FindAndAlertInSurroundings();
    }

    protected virtual void OnSwitchToAttack()
    {
        
    }

    private void OnAttackDistanceReach()
    {
        m_AnimatorController.SetIdle();
        ChangeState(AgentState.Attack);
    }

    private void OnStartChase()
    {
        m_AnimatorController.SetRunningPose();
        //ChangeState(AgentState.Chasing);
    }

    [ContextMenu("Suspecious State")]
    private void SuspeciousState()
    {
        ChangeState(AgentState.Suspicious);
    }
    
    private void CheckCurrentTarget()
    {
        GameObject underViewObject = m_BotLook.ObjectUnderView(m_Target);
        if (underViewObject.TryGetComponent(out m_PlayerController))
        {
            ChangeState(AgentState.Chasing);
        }
    }

    protected virtual void OnObjectEnterRange(string trigger, GameObject enteredObject)
    {
        if (m_State is not (AgentState.Idle or AgentState.Patrolling))
            return;
        
        Debug.LogError("OnObjectEnter");

        if (trigger == "Player")
        {
            AssignTarget(enteredObject);
        }
    }

    public void AssignTarget(GameObject target)
    {
        m_Target = target.transform;
        ChangeState(AgentState.Suspicious);
    }

    public void AlertPrompt(GameObject target)
    {
        m_Target = target.transform;
        ChangeState(AgentState.Chasing);
    }

    private bool _isSurroundingsAlerted = false;
    
    private void FindAndAlertInSurroundings()
    {
        if (_isSurroundingsAlerted)
            return;

        _isSurroundingsAlerted = true;
        Collider [] colliders = Physics.OverlapSphere(transform.position, _alertRadius);

        foreach (var colliderObject in colliders)
        {
            if (colliderObject.TryGetComponent(out NavigationAgent navigationAgent))
            {
                if (navigationAgent == this)
                    continue;

                navigationAgent.AlertPrompt(m_Target.gameObject);
            }
        }
    }
    
    protected virtual  void OnObjectExitRange(string trigger, GameObject enteredObject)
    {
     //   if(m_State is not (AgentState.Attack or AgentState.Chasing or AgentState.Dead))
    //        return;

      //  if (m_Target == enteredObject.transform)
     //   {
           // m_Target = null;
            //ChangeState(m_PreviousState);
     //   }
    }
}
