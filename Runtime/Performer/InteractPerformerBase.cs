using System.Threading;
using UnityEngine;

namespace TW.Interaction
{
	public abstract class InteractPerformerBase : MonoBehaviour
	{
		public abstract void Interacting(InteractOperator interactOperator, InteractActivityEvent activityEvent);

		public abstract Awaitable InteractAsync(InteractOperator interactOperator, InteractActivityEvent activityEvent, CancellationToken cancellationToken);

	}
}
