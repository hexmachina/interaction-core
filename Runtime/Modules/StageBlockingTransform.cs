using UnityEngine;

namespace TW.Interaction
{
	public class StageBlockingTransform : StageBlockingBase
	{
		[SerializeField] private Transform _stageTransform;
		[SerializeField] private Vector3 offset;

		public override bool EvaluateStaging(Transform origin, Vector3 target, float distance, out Vector3 output)
		{
			output = !_stageTransform ? origin.TransformPoint(offset) : _stageTransform.TransformPoint(offset);
			return true;
		}

		public override void OnDrawGizmos(Transform origin)
		{
#if UNITY_EDITOR
			Gizmos.color = Color.red;
			Vector3 pos = origin.TransformPoint(offset);
			if (_stageTransform)
			{
				pos = _stageTransform.TransformPoint(offset);
			}

			Gizmos.color = Color.green;
			Gizmos.DrawRay(pos, Vector3.up * 0.5f);
			Gizmos.DrawRay(pos - Vector3.right * 0.5f, Vector3.right);
			Gizmos.DrawRay(pos - Vector3.forward * 0.5f, Vector3.forward);
#endif
		}

		public override Vector3 GetStagePosition(Transform origin, Vector3 target)
		{
			return !_stageTransform ? origin.TransformPoint(offset) : _stageTransform.TransformPoint(offset);
		}
	}
}
