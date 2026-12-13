using UnityEngine;

namespace Chromolithograph
{
    /// <summary>
    /// Two whole-print changes a game can switch on from code, for a different way of seeing (a ghost's view, a dream,
    /// a memory). Both are shader globals, so they apply to every camera the print runs on.
    /// <list type="bullet">
    /// <item><b>Monotone</b>: the finished print redrawn in one ink on paper, its lightest tones lifted out to bare paper.</item>
    /// <item><b>Veil</b>: dense mist over everything that stands where a top-down world mask is dark (and over the sky), so
    /// an area can end in a wall of fog. The mask is any texture whose red channel is 1 where the world is clear.</item>
    /// </list>
    /// </summary>
    public static class ChromoVeil
    {
        static readonly int VeilMap = Shader.PropertyToID("_ChromoVeilMap");
        static readonly int Veil1 = Shader.PropertyToID("_ChromoVeil1");
        static readonly int Veil2 = Shader.PropertyToID("_ChromoVeil2");
        static readonly int VeilColor = Shader.PropertyToID("_ChromoVeilColor");
        static readonly int Mono = Shader.PropertyToID("_ChromoMono");
        static readonly int MonoInk = Shader.PropertyToID("_ChromoMonoInk");
        static readonly int MonoPaper = Shader.PropertyToID("_ChromoMonoPaper");

        /// <summary>
        /// Redraws the print in one ink. <paramref name="amount"/> 0 = off, 1 = fully monotone. <paramref name="paperLift"/>:
        /// share of the lightest tones left as bare paper (0..1). <paramref name="curve"/> above 1 keeps more paper in the
        /// middle tones. <paramref name="paper"/>'s alpha is how much it replaces the palette's paper colour.
        /// </summary>
        public static void SetMonotone(float amount, Color ink, Color paper, float paperLift = 0.3f, float curve = 1.4f)
        {
            Shader.SetGlobalVector(Mono, new Vector4(Mathf.Clamp01(amount), Mathf.Clamp01(paperLift), Mathf.Max(0.05f, curve), 0f));
            Shader.SetGlobalVector(MonoInk, (Vector4)ink.linear);
            Vector4 p = paper.linear;
            p.w = paper.a;
            Shader.SetGlobalVector(MonoPaper, p);
        }

        /// <summary>Switches Monotone off.</summary>
        public static void ClearMonotone() => Shader.SetGlobalVector(Mono, Vector4.zero);

        /// <summary>
        /// Covers the print in <paramref name="mist"/> where <paramref name="mask"/> (red, sampled top-down over the world
        /// rectangle <paramref name="worldXZ"/>: x/y = world x/z) is below <paramref name="clearAt"/>, fading over
        /// <paramref name="softness"/>. Outside the rectangle, and in the sky, counts as dark. A null mask veils nothing but
        /// the mask's absence: everything stays clear. <paramref name="amount"/> 0 = off.
        /// </summary>
        public static void SetVeil(Texture mask, Rect worldXZ, Color mist, float amount = 1f, float clearAt = 0.4f, float softness = 0.15f)
        {
            Shader.SetGlobalTexture(VeilMap, mask != null ? mask : Texture2D.whiteTexture);
            Shader.SetGlobalVector(Veil1, new Vector4(Mathf.Clamp01(amount), clearAt, Mathf.Max(0.001f, softness), mask != null ? 1f : 0f));
            Shader.SetGlobalVector(Veil2, new Vector4(worldXZ.xMin, worldXZ.yMin, worldXZ.xMax, worldXZ.yMax));
            Shader.SetGlobalVector(VeilColor, (Vector4)mist.linear);
        }

        /// <summary>Switches the Veil off.</summary>
        public static void ClearVeil() => Shader.SetGlobalVector(Veil1, Vector4.zero);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetGlobals()
        {
            ClearMonotone();
            ClearVeil();
        }
    }
}
