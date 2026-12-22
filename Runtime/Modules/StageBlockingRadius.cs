using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TW.Interaction
{
	[System.Serializable]
	public class StageBlockingRadius : StageBlockingBase
	{
		public enum RadiusTier
		{
			Inside = 0,
			Upon = 1,
			Outside = 2

		}
		[SerializeField] private Transform _target;
		[SerializeField] private RadiusTier _tier = RadiusTier.Inside;
		[SerializeField] private float radius = 0.2f;
		public override bool EvaluateStaging(Transform origin, float distance, out Vector3 output)
		{
			var org = origin.position;
			var pos = org;
			pos.y = _target.position.y;

			var heading = pos - _target.position;
			output = origin.position;

			switch (_tier)
			{
				case RadiusTier.Inside:
					if (heading.magnitude < radius)
					{
						return true;
					}
					output = _target.position + (heading.normalized * (radius - distance));

					break;
				case RadiusTier.Upon:
					var diff = radius - heading.magnitude;
					if (Mathf.Abs(diff) < distance)
					{
						return true;
					}
					output = _target.position + (heading.normalized * radius);
					break;
				case RadiusTier.Outside:
					if (heading.magnitude > radius)
					{
						return true;
					}
					output = _target.position + (heading.normalized * (radius + distance));
					break;
			}

			//Debug.DrawRay(pos, heading, Color.red, 2f);

			return false;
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

			return _target.position - (heading.normalized * radius);

		}

	}

}
