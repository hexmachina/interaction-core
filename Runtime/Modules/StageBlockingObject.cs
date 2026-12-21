using UnityEngine;

namespace TW.Interaction
{
	[System.Serializable]
	public class StageBlockingObject : StageBlockingBase
	{
		[SerializeField] private StageMonoBehaviourBase _object;
		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			return _object.EvaluateStaging(origin, distance, out output);
		}

		public override void OnDrawGizmos(Transform origin, Color color)
		{
			return;
		}

		public override Vector3 GetStagePosition(Transform origin)
		{
			return _object.StagingPosition(origin);
		}
	}

}

