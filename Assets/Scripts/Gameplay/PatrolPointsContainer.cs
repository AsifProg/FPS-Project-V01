using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolPointsContainer : MonoBehaviour
{
   [field: SerializeField] public List<PatrolPoint> PatrolPoints { get; private set; }

   [ContextMenu("Get Child Points")]
   public void GetChildPoints()
   {
      PatrolPoints = new List<PatrolPoint>();
      PatrolPoints.AddRange(GetComponentsInChildren<PatrolPoint>());
   }
}
