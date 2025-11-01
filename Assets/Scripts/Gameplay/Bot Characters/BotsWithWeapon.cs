using System.Collections;
using System.Collections.Generic;
using Gameplay.Weapons;
using UnityEngine;

public class BotsWithWeapon : NavigationAgent
{
   [SerializeField] private float m_BotAttackRate;
   [SerializeField] private PlayerHealthController m_PlayerHealth;
   [SerializeField] private SimpleWeapon _simpleWeapon;
   [SerializeField] private float m_EnemyDamge;

   private float m_NextShotTime;

   public override void AttackState()
   {
      base.AttackState();

      if (Time.time < m_NextShotTime)
         return;
      
      m_NextShotTime = Time.time + m_BotAttackRate;
      
      if (_simpleWeapon == null)
         m_AnimatorController.Punch(ApplyDamageWithWeapon);
      
      else
         m_AnimatorController.ShootWeapon(ApplyDamageWithWeapon);
   }

   private void ApplyDamageWithWeapon()
   {
      if (_simpleWeapon == null)
         return;
      
      _simpleWeapon.Fire();
      if (m_Target.TryGetComponent(out HealthController healthController))
      {
         Debug.Log(healthController.CurrentHealth());
         healthController.ApplyDamage(m_EnemyDamge);
      }
   }
   
   protected override void OnSwitchToAttack()
   {
      base.OnSwitchToAttack();
      m_AnimatorController.SetAimPose(true);
   }

   protected override void OnSwitchToChase()
   {
      base.OnSwitchToChase();
      m_AnimatorController.SetAimPose(false);
   }
}
