using System.Collections.Generic;
using UnityEngine;

namespace Chromolithograph
{
    /// <summary>
    /// Prints this object (and, by default, its children) in its own colours even while the whole print is redrawn in
    /// one ink (<see cref="ChromoVeil.SetMonotone"/>): a spot of a second ink on a monotone plate, for something that
    /// must stand out from a ghost's-eye view. Everything else about how it prints is unchanged, and with Monotone off it
    /// does nothing. Amount can be changed every frame (1 = all its own colour, 0 = monotone like the rest).
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class ChromoSpotInk : MonoBehaviour
    {
        [Tooltip("How much it keeps its own colours through Monotone. 1 = all of them, 0 = printed in the one ink like everything else.")]
        [Range(0f, 1f)] public float amount = 1f;

        [Tooltip("Mark the renderers on child objects too.")]
        public bool includeChildren = true;

        static readonly List<ChromoSpotInk> all = new List<ChromoSpotInk>();
        public static IReadOnlyList<ChromoSpotInk> All => all;

        readonly List<Renderer> renderers = new List<Renderer>();
        public IReadOnlyList<Renderer> Renderers => renderers;

        float nextCheck;

        /// <summary>How much it keeps its own colours (0..1).</summary>
        public float Amount
        {
            get => amount;
            set => amount = Mathf.Clamp01(value);
        }

        void OnEnable()
        {
            Refresh();
            if (!all.Contains(this)) all.Add(this);
        }

        void OnDisable() => all.Remove(this);

        void OnValidate()
        {
            if (isActiveAndEnabled) Refresh();
        }

        void OnTransformChildrenChanged()
        {
            if (isActiveAndEnabled) Refresh();
        }

        void LateUpdate()
        {
            if (!includeChildren || !Application.isPlaying || Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.5f;
            Refresh();
        }

        /// <summary>Gathers the renderers again.</summary>
        public void Refresh()
        {
            renderers.Clear();
            if (includeChildren) GetComponentsInChildren(true, renderers);
            else if (TryGetComponent(out Renderer own)) renderers.Add(own);
            renderers.RemoveAll(r => r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer);
        }
    }
}
