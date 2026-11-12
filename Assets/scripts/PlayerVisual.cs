using UnityEngine;

namespace RunnerGame
{
    // Visual-only glass marble: a clear, glossy shell with a glowing swirl core in
    // the theme colour. The physics root keeps its rotation frozen; only this child
    // rolls, so swapping the model never changes physics.
    public sealed class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private Material coreMaterial = null;
        [Range(0.3f, 0.9f)] [SerializeField] private float coreSize = 0.72f;
        private Rigidbody body;
        private float radius;
        private Renderer shell;
        private Renderer core;
        private Material shellInstance, coreInstance;
        private Texture2D swirl;

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody>();
            // Unity's sphere mesh has radius 0.5 in local space.
            radius = Mathf.Max(0.01f, 0.5f * transform.lossyScale.x);
            shell = GetComponent<Renderer>();
            shell.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // the core casts the shadow
            if (coreMaterial == null) return;
            GameObject inner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            inner.name = "Core";
            Destroy(inner.GetComponent<Collider>()); // physics lives on the root only
            inner.transform.SetParent(transform, false);
            inner.transform.localScale = Vector3.one * coreSize;
            core = inner.GetComponent<Renderer>();
            core.sharedMaterial = coreMaterial;
        }

        public void ApplyTheme(LevelTheme theme)
        {
            shellInstance = new Material(shell.sharedMaterial);
            Color tint = Color.Lerp(Color.white, theme.Marble, 0.7f); // coloured glass
            tint.a = shell.sharedMaterial.color.a;
            shellInstance.color = tint;
            shell.sharedMaterial = shellInstance;
            if (core == null) return;
            coreInstance = LevelTheme.Glowing(coreMaterial, theme.Marble, 0.9f);
            swirl = LevelTheme.Swirl(theme.Marble);
            coreInstance.mainTexture = swirl;
            core.sharedMaterial = coreInstance;
        }

        private void LateUpdate()
        {
            if (body == null) return;
            Vector3 velocity = body.linearVelocity;
            velocity.y = 0f;
            float speed = velocity.magnitude;
            if (speed < 0.001f) return;
            // Rolling without slipping: angle = distance / radius around the axis
            // perpendicular to the direction of travel.
            Vector3 axis = Vector3.Cross(Vector3.up, velocity / speed);
            float degrees = speed * Time.deltaTime / radius * Mathf.Rad2Deg;
            transform.Rotate(axis, degrees, Space.World);
        }

        private void OnDestroy()
        {
            if (shellInstance != null) Destroy(shellInstance);
            if (coreInstance != null) Destroy(coreInstance);
            if (swirl != null) Destroy(swirl);
        }
    }
}
