using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TW.Interaction
{
	[System.Serializable]
	public class StageBlockingRadius : StageBlockingBase
	{
		[SerializeField] private Transform _target;
		[SerializeField] private float radius = 0.2f;
		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			var org = origin.position;
			var pos = org;
			pos.y = _target.position.y;

			var heading = _target.position - pos;
			if (heading.magnitude < radius)
			{
				output = _target.position;
				return true;
			}

			output = _target.position - (heading.normalized * radius);
			var mag = (pos - output).magnitude;
			if (heading.magnitude < mag)
			{
				mag = heading.magnitude;
			}
			Debug.DrawRay(pos, heading, Color.red, 2f);
			return mag > distance;
		}

		public override void OnDrawGizmos(Transform origin, Color color)
		{
#if UNITY_EDITOR
			if (_target == null)
			{
				return;
			}
			Handles.color = color;
			Handles.DrawWireDisc(_target.position, Vector3.up, radius);
			if (origin == null)
			{
				return;
			}
			var pos = origin.position;
			pos.y = _target.position.y;
			var heading = _target.position - pos;

			var staging = _target.position - (heading.normalized * radius);
			Debug.DrawRay(staging, heading, color);
			Debug.DrawRay(staging, Vector3.up, color);
#endif
		}

		public override Vector3 GetStagePosition(Transform origin)
		{
			var pos = origin.position;
			pos.y = _target.position.y;
			var heading = _target.position - pos;
			if (heading.magnitude < radius)
			{
				return _target.position;
			}
			var staging = _target.position - (heading.normalized * radius);

			return staging;
		}

	}

}
