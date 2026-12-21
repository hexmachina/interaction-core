using UnityEngine;

namespace TW.Interaction
{
	public class StageBlockingTransform : StageBlockingBase
	{
		[SerializeField] private Transform _stageTransform;
		[SerializeField] private Vector3 _offset;

		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			output = GetStagePosition(origin);
			return true;
		}

		public override void OnDrawGizmos(Transform origin)
		{
#if UNITY_EDITOR
			Gizmos.color = Color.red;
			Vector3 pos = origin.TransformPoint(_offset);
			if (_stageTransform)
			{
				pos = _stageTransform.TransformPoint(_offset);
			}

			Gizmos.color = Color.green;
			Gizmos.DrawRay(pos, Vector3.up * 0.5f);
			Gizmos.DrawRay(pos - Vector3.right * 0.5f, Vector3.right);
			Gizmos.DrawRay(pos - Vector3.forward * 0.5f, Vector3.forward);
#endif
		}

		public override Vector3 GetStagePosition(Transform origin)
		{
			return !_stageTransform ? origin.TransformPoint(_offset) : _stageTransform.TransformPoint(_offset);
		}
	}
}
