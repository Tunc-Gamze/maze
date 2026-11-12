using UnityEngine;

namespace RunnerGame
{
    // The goal glows in the marble's colour and gently pulses, so it reads as
    // "this is where the ball belongs".
    public sealed class GoalBeacon : MonoBehaviour
    {
        private Material material;
        private Color color;
        private Vector3 baseScale;

        public void Initialize(Material instance, Color glow)
        {
            material = instance;
            color = glow;
            baseScale = transform.localScale;
        }

        private void Update()
        {
            if (material == null) return;
            // Unscaled time: keeps pulsing on pause/win screens, which is harmless and looks alive.
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.2f);
            material.SetColor("_EmissionColor", color * Mathf.Lerp(0.25f, 0.85f, pulse));
            float grow = Mathf.Lerp(1f, 1.12f, pulse);
            transform.localScale = new Vector3(baseScale.x * grow, baseScale.y, baseScale.z * grow);
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
