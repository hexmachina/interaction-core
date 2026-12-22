using UnityEngine;

namespace TW.Interaction
{
	[System.Serializable]
	public class StageDirectionTransform : StageDirectionBase
	{
		[SerializeField] private Transform _target;
		public override Vector3 GetStageDirection(Transform origin, Vector3 target)
		{
			return _target.forward;
		}
	}
}
