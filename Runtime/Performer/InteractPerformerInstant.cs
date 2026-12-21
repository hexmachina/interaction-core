using System.Threading;
using UnityEngine;

namespace TW.Interaction
{
	public class InteractPerformerInstant : InteractPerformerBase
	{
		public override async Awaitable InteractAsync(InteractOperator interactOperator, InteractActivityEvent activityEvent, CancellationToken cancellationToken)
		{

			interactOperator.PerformInteract();
			interactOperator.CompleteInteract();
			await Awaitable.EndOfFrameAsync();
		}

		public override void Interacting(InteractOperator interactOperator, InteractActivityEvent activityEvent)
		{
			interactOperator.PerformInteract();
			interactOperator.CompleteInteract();
		}
	}
}
