using UnityEngine;

namespace TW.Interaction
{
	[System.Serializable]
	public class StageBlockingTransform : StageBlockingBase
	{
		[SerializeField] private Transform _stageTransform;
		[SerializeField] private Vector3 _offset;

		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			output = GetStagePosition(origin);

			var heading = _stageTransform.position - origin.position;
			return heading.magnitude <= distance;
		}

		public override void OnDrawGizmos(Transform origin, Color color)
		{
#if UNITY_EDITOR
			if (origin == null && _stageTransform == null) return;
			Vector3 pos = _offset;

			if (_stageTransform)
			{
				pos = _stageTransform.TransformPoint(_offset);
			}

			Gizmos.color = color;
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
