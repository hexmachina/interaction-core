using UnityEngine;

namespace TW.Interaction
{
	[System.Serializable]
	public class StageBlockingNone : StageBlockingBase
	{
		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			output = GetStagePosition(origin);
			return true;
		}

		public override void OnDrawGizmos(Transform origin, Color color)
		{
		}

		public override Vector3 GetStagePosition(Transform origin)
		{
			return origin.transform.position;
		}
	}

}
