using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace TW.Interaction
{
	[DisallowMultipleComponent]
	public class InteractableObject : MonoBehaviour, IInteractable
	{
		[SerializeField] private LocalizedString _title;
		[SerializeField] private List<InteractableActivity> _activities = new();
		[Header("Ownership")]
		[SerializeField] private InteractOperator _bidder;
		[SerializeField] private bool _isAcquirable = false;
		[SerializeField] private InteractOperator _acquirer;

		public event EventHandler<InteractOperator> OnAcquirerChanged;
		public event EventHandler<InteractOperator> OnClaimedChanged;

		public InteractOperator Bidder
		{
			get => _bidder;
			set
			{
				if (_bidder == value || (value != null && _acquirer != null))
				{
					return;
				}
				_bidder = value;
				OnClaimedChanged?.Invoke(this, _bidder);
			}
		}

		public InteractOperator Acquirer => _acquirer;

		public IReadOnlyList<InteractableActivity> Activities => _activities;

		public bool IsAvailable => _bidder == null && _acquirer == null;

		public LocalizedString Title
		{
			get => _title;
			set => _title = value;
		}

		public void SetAcquirer(InteractOperator acquirer)
		{
			if (!_isAcquirable || acquirer == _acquirer)
			{
				return;
			}
			_acquirer = acquirer;
			if (_acquirer != null)
			{
				_bidder = null;
			}
			OnAcquirerChanged?.Invoke(this, acquirer);
		}

		public bool ValidateInteract(InteractOperator user)
		{
			return true;
		}

		public void Interact(InteractActivityEvent interactActivityEvent)
		{
			if (!isActiveAndEnabled)
			{
				return;
			}
			SetAcquirer(interactActivityEvent.user);
			interactActivityEvent.activity.PerformInteract(interactActivityEvent.user);
		}

		public void CancelInteract(InteractActivityEvent interactActivityEvent)
		{
			if (!isActiveAndEnabled)
			{
				return;
			}
			interactActivityEvent.activity.CancelInteract();
		}

		public void StartPrimaryInteractByComponent(Component component)
		{
			if (component is not InteractOperator interactOperator && !component.TryGetComponent<InteractOperator>(out interactOperator))
			{
				return;
			}
			int index = 0;
			StartInteract(interactOperator, index);
		}

		public void StartSecondaryInteractByComponent(Component component)
		{
			if (component is not InteractOperator interactOperator && !component.TryGetComponent<InteractOperator>(out interactOperator))
			{
				return;
			}
			int index = 1;
			StartInteract(interactOperator, index);
		}

		public void StartInteract(InteractOperator interactOperator, int index)
		{
			if (index < 0 || index >= Activities.Count)
			{
				throw new ArgumentOutOfRangeException($"{index} is out of range.");
			}
			InteractActivityEvent activityEvent = new() { interactable = this, activity = Activities[index], user = interactOperator };
			interactOperator.StartInteract(activityEvent);
		}

		private void OnDrawGizmosSelected()
		{
			if (!isActiveAndEnabled)
			{
				return;
			}
			foreach (var item in _activities)
			{
				item.StageInstruction.OnDrawGizmos(null, Color.red);
			}
		}
	}
}
