using System.Collections;
using UnityEngine;

namespace hb.Cicada
{
    public class PulsingText : MonoBehaviour
    {

        // Grow parameters
        [SerializeField] float approachSpeed = 0.0015f;
        [SerializeField] float growthBound = 3.1f;
        [SerializeField] float shrinkBound = 2.8f;
        [SerializeField] float currentRatio = 2;

        // The text object we're trying to manipulate
        //private Image img;

        // And something to do the manipulating
        private Coroutine routine;
        private bool keepGoing = true;

        // Attach the coroutine
        void Awake()
        {
            // Find the text  element we want to use
            //this.img = this.gameObject.GetComponent<Image>();

            // Then start the routine
            this.routine = StartCoroutine(this.Pulse());
        }

        IEnumerator Pulse()
        {
            // Run this indefinitely
            while (keepGoing)
            {
                // Get bigger for a few seconds
                while (this.currentRatio != this.growthBound)
                {
                    // Determine the new ratio to use
                    currentRatio = Mathf.MoveTowards(currentRatio, growthBound, approachSpeed);

                    // Update our text element
                    this.gameObject.transform.localScale = Vector3.one * currentRatio;

                    yield return new WaitForEndOfFrame();
                }

                // Shrink for a few seconds
                while (this.currentRatio != this.shrinkBound)
                {
                    // Determine the new ratio to use
                    currentRatio = Mathf.MoveTowards(currentRatio, shrinkBound, approachSpeed);

                    // Update our text element
                    this.gameObject.transform.localScale = Vector3.one * currentRatio;

                    yield return new WaitForEndOfFrame();
                }
            }
        }
    }
}
