using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;

namespace hb.Cicada 
{
    public class Door : MonoBehaviour, IInteractable
    {
        /// <summary>
        /// Text displayed to the player when interacting with the door.
        /// </summary>
        [Tooltip("What is shown to the player when opening or closing the door")]
        public string interactionName = "Open/Close";

        /// <summary>
        /// The pivot point around which the door rotates.
        /// </summary>
        public Transform pivot;

        /// <summary>
        /// Controls the speed of the door's rotation transition.
        /// Higher values make the door movement faster and rougher.
        /// </summary>
        public float roughness = 10;

        /// <summary>
        /// The rotation of the door when it is fully open.
        /// </summary>
        public Vector3 openRotation = new Vector3(0, -90, 0);

        /// <summary>
        /// The target rotation of the door during the transition.
        /// </summary>
        private Vector3 targetRotation;

        /// <summary>
        /// The default rotation of the door when it is closed.
        /// </summary>
        private Vector3 defaultRotation;

        // Timer for potential future use (currently not used)
        private float timer;

        /// <summary>
        /// Indicates whether the door is open or closed.
        /// </summary>
        public bool isOpen { get; protected set; }

        [Space(40)]
        [Header("Non Normal Fields")]

        [SerializeField] public bool isLocked;

        /// <summary>
        /// The transform of the player who last interacted.
        /// </summary>
        public Transform interactionSource { get; protected set; }

        // Key Required
        [SerializeField] KeyProfileData keyRequired;

        [SerializeField] private bool isDouble;
        [SerializeField] private Door doorPair;

        [Header("Audio")]
        private Audio doorOpenAudio;
        private Audio doorCloseAudio;
        private Audio doorLockedAudio;
        private Audio doorUnlockedAudio;

        [SerializeField] private AudioProfile doorOpenSFX;
        [SerializeField] private AudioProfile doorCloseSFX;
        [SerializeField] private AudioProfile doorLockedSFX;
        [SerializeField] private AudioProfile doorUnlockedSFX;

        /// Initializes the door's default rotation.
        protected virtual void Start()
        {
            defaultRotation = pivot.eulerAngles;

            if (isLocked)
            {
                interactionName = "Locked";

                if (keyRequired == null)
                {
                    Debug.LogWarning($"Door '{gameObject.name}' has no keyRequired assigned.");
                    return;
                }

                if (Pickable.keyPickupEvents.TryGetValue(keyRequired, out var existingEvent))
                {
                    existingEvent.AddListener(OnKeyPickedUp);
                }
                else
                {
                    var newEvent = new UnityEvent<GameObject>();
                    newEvent.AddListener(OnKeyPickedUp);
                    Pickable.keyPickupEvents[keyRequired] = newEvent;
                }
            }
                

            
        }

        private void OnEnable()
        {
            // AUDIO SET UP
            doorOpenAudio = new Audio();
            doorOpenAudio.Setup(this, doorOpenSFX);

            doorCloseAudio = new Audio();
            doorCloseAudio.Setup(this, doorCloseSFX);

            if (isLocked)
            {
                doorLockedAudio = new Audio();
                doorLockedAudio.Setup(this, doorLockedSFX);
                
                doorUnlockedAudio = new Audio();
                doorUnlockedAudio.Setup(this, doorUnlockedSFX);

            }

            


        }

        /// <summary>
        /// Smoothly rotates the door towards the target rotation on every frame update.
        /// </summary>
        protected virtual void Update()
        {
            // Smoothly rotate the door towards the target rotation using Lerp for a smooth transition
            pivot.rotation = Quaternion.Lerp(pivot.rotation, Quaternion.Euler(defaultRotation + targetRotation), Time.deltaTime * roughness);

        }

        /// <summary>
        /// Gets the interaction text that the player will see.
        /// </summary>
        /// <returns>The interaction name.</returns>
        public virtual string GetInteractionName()
        {
            return interactionName;
        }

        private bool hasKey(InteractionsManager source)
        {
            return source.Inventory.keys.Any(item => item.identifier == keyRequired);
        }

        private void OnKeyPickedUp(GameObject playerObj)
        {
            if (isLocked)
            {
                interactionName = "Unlock";
            }
        }


        // Handles the interaction when a player interacts with the door using the InteractionsManager.
        // Toggles the door state (open/close) based on its current state.
        public virtual void Interact(InteractionsManager source)
        {

            if (!isLocked)
            {
                // Toggle the door state (open/close)
                isOpen = !isOpen;

                if (isDouble)
                {
                    doorPair.Interact(source);
                }

                if (isOpen)
                {
                    // Calculate the direction from the source to the door and set the target rotation
                    Vector3 dir = (source.transform.position - transform.position).normalized;
                    targetRotation.x = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.x;
                    targetRotation.y = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.y;
                    targetRotation.z = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.z;

                    doorOpenAudio.PlayOneShot();
                }
                else
                {
                    // Reset the target rotation to zero when the door is closed
                    targetRotation = Vector3.zero;
                    
                    doorCloseAudio.PlayOneShot();
                }
            }
            else
            {
                if (hasKey(source))
                {
                    doorUnlockedAudio.PlayOneShot();
                    isLocked = false;
                    interactionName = "Open";
                }
                else
                {
                    doorLockedAudio.PlayOneShot();
                }

                
            }
        }

        /// <summary>
        /// Handles the interaction using a Transform as the source.
        /// Toggles the door state (open/close) based on its current state.
        /// </summary>
        /// <param name="source">The Transform triggering the interaction.</param>
        public virtual void Interact(Transform source)
        {
            interactionSource = source;

            // Toggle the door state (open/close)
            isOpen = !isOpen;

            if (isOpen)
            {
                // Calculate the direction from the source to the door and set the target rotation
                Vector3 dir = (source.position - transform.position).normalized;
                targetRotation.x = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.x;
                targetRotation.y = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.y;
                targetRotation.z = -Mathf.Sign(Vector3.Dot(transform.right, dir)) * openRotation.z;
            }
            else
            {
                // Reset the target rotation to zero when the door is closed
                targetRotation = Vector3.zero;
            }
        }
    }

}