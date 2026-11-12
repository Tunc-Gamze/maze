using System;
using UnityEngine;

namespace RunnerGame
{
    public enum Pattern { Wood, Stone, Brushed, Ice, Jade }

    // What the toy maze is "made of". Every four levels the walls, floor and
    // background change material. Textures are generated in code (tileable,
    // 128 px) so the build needs no extra image assets.
    public sealed class LevelTheme
    {
        public const int LevelsPerTheme = 4;
        public readonly string Name;
        public readonly Pattern Pattern;
        public readonly Color WallA, WallB, FloorA, FloorB, Background;
        // Marble: the hero colour (also used by the goal). Gem: collectible colour, kept distinct.
        public readonly Color Marble, Gem;
        public readonly float WallMetallic, WallGloss, FloorGloss;

        private LevelTheme(string name, Pattern pattern, Color wallA, Color wallB, Color floorA, Color floorB,
            Color background, float wallMetallic, float wallGloss, float floorGloss, Color marble, Color gem)
        {
            Marble = marble; Gem = gem;
            Name = name; Pattern = pattern; WallA = wallA; WallB = wallB; FloorA = floorA; FloorB = floorB;
            Background = background; WallMetallic = wallMetallic; WallGloss = wallGloss; FloorGloss = floorGloss;
        }

        private static Color Hex(uint rgb) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

        public static readonly LevelTheme[] All =
        {
            new LevelTheme("Ahşap", Pattern.Wood, Hex(0xC8955A), Hex(0x8A5A2E), Hex(0x4A2E1A), Hex(0x2E1B0F),
                Hex(0x1A120C), 0f, 0.35f, 0.25f, Hex(0xFF7A1A), Hex(0x2BE38A)),
            new LevelTheme("Taş", Pattern.Stone, Hex(0xA7A9AC), Hex(0x6B6E73), Hex(0x3A3F47), Hex(0x24282E),
                Hex(0x121417), 0f, 0.15f, 0.2f, Hex(0x33D1FF), Hex(0xFF3B5C)),
            new LevelTheme("Pirinç", Pattern.Brushed, Hex(0xE2B451), Hex(0xA87A2A), Hex(0x4A1420), Hex(0x2C0A12),
                Hex(0x140609), 0.85f, 0.72f, 0.1f, Hex(0x3DA5FF), Hex(0x2BE38A)),
            new LevelTheme("Buz", Pattern.Ice, Hex(0xD8F1FF), Hex(0x8EC9EC), Hex(0x1E3A5F), Hex(0x10233D),
                Hex(0x08111E), 0.1f, 0.9f, 0.6f, Hex(0x8CFAFF), Hex(0xC06BFF)),
            new LevelTheme("Yeşim", Pattern.Jade, Hex(0x5FBF8E), Hex(0x1F6E4A), Hex(0x10302A), Hex(0x081C18),
                Hex(0x06100D), 0.05f, 0.8f, 0.3f, Hex(0xFFD23D), Hex(0xFF3B5C)),
        };

        public static LevelTheme For(int levelIndex) =>
            All[Mathf.Clamp(levelIndex, 0, int.MaxValue) / LevelsPerTheme % All.Length];

        // --- Materials ---------------------------------------------------------------

        public Material WallMaterial(Material template) =>
            Make(template, Generate(Pattern, WallA, WallB, 1), WallMetallic, WallGloss);

        public Material FloorMaterial(Material template) =>
            Make(template, Generate(Pattern, FloorA, FloorB, 2), 0f, FloorGloss);

        private static Material Make(Material template, Texture2D texture, float metallic, float gloss)
        {
            // Copy the project's Standard material so the shader is guaranteed to be in the build.
            var material = new Material(template) { color = Color.white, mainTexture = texture };
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Glossiness", gloss);
            return material;
        }

        // Emissive copy of a template (gem, goal, marble core) in the given colour.
        public static Material Glowing(Material template, Color color, float glow)
        {
            var material = new Material(template) { color = color };
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * glow);
            return material;
        }

        // Swirl stripes for the marble core so rolling is clearly visible.
        public static Texture2D Swirl(Color color)
        {
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "Swirl" };
            var pixels = new Color32[64 * 64];
            Color light = Color.Lerp(color, Color.white, 0.75f);
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float u = x / 64f, v = y / 64f;
                float band = Mathf.Sin((u * 3f + v + 0.15f * Mathf.Sin(v * Mathf.PI * 4f)) * Mathf.PI * 2f);
                pixels[y * 64 + x] = Color.Lerp(color, light, band > 0.55f ? 1f : 0f);
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return texture;
        }

        // --- Procedural, tileable textures ----------------------------------------------

        private const int Size = 128;

        private static Texture2D Generate(Pattern pattern, Color a, Color b, int seed)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = pattern + " " + seed
            };
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float u = x / (float)Size, v = y / (float)Size;
                pixels[y * Size + x] = Color.Lerp(b, a, Mathf.Clamp01(Shade(pattern, u, v, seed)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true); // upload and free the CPU copy
            return texture;
        }

        // 0 = dark tone (b), 1 = light tone (a).
        private static float Shade(Pattern pattern, float u, float v, int seed)
        {
            const float Tau = Mathf.PI * 2f;
            switch (pattern)
            {
                case Pattern.Wood:
                    // Long grain lines, gently wavy, with fine fibres.
                    float grain = Mathf.Sin((v * 9f + Fbm(u, v, 4, seed) * 1.6f) * Tau);
                    return 0.55f + 0.3f * grain + 0.15f * (Noise(u * 32f, v * 2f, 32, 2, seed + 7) - 0.5f);
                case Pattern.Stone:
                    // Speckled granite: mottling plus small dark flecks.
                    float speck = Noise(u * 32f, v * 32f, 32, 32, seed + 3) > 0.82f ? -0.35f : 0f;
                    return 0.35f + 0.6f * Fbm(u, v, 8, seed) + speck;
                case Pattern.Brushed:
                    // Horizontal brush strokes on polished metal.
                    return 0.5f + 0.35f * (Noise(u * 4f, v * 64f, 4, 64, seed) - 0.5f) + 0.25f * (Fbm(u, v, 4, seed) - 0.5f);
                case Pattern.Ice:
                    // Pale with thin bright cracks.
                    float crack = Mathf.Abs(Fbm(u, v, 4, seed) - 0.5f) < 0.025f ? 0.45f : 0f;
                    return 0.55f + 0.3f * Fbm(u, v, 8, seed + 5) + crack;
                case Pattern.Jade:
                    // Swirling veins of light and dark green.
                    float vein = Mathf.Sin((u * 2f + v * 3f + Fbm(u, v, 4, seed) * 2.5f) * Tau);
                    return 0.5f + 0.4f * vein * vein * Mathf.Sign(vein);
                default:
                    throw new ArgumentOutOfRangeException(nameof(pattern));
            }
        }

        // Fractal value noise, tileable on the unit square.
        private static float Fbm(float u, float v, int baseCells, int seed)
        {
            float sum = 0f, amplitude = 0.5f, total = 0f;
            for (int octave = 0, cells = baseCells; octave < 4; octave++, cells *= 2, amplitude *= 0.5f)
            {
                sum += amplitude * Noise(u * cells, v * cells, cells, cells, seed + octave * 31);
                total += amplitude;
            }
            return sum / total;
        }

        // Smooth value noise on a grid that wraps every periodX/periodY cells.
        private static float Noise(float x, float y, int periodX, int periodY, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float Corner(int cx, int cy) => Hash(Wrap(cx, periodX), Wrap(cy, periodY), seed);
            return Mathf.Lerp(Mathf.Lerp(Corner(x0, y0), Corner(x0 + 1, y0), fx),
                Mathf.Lerp(Corner(x0, y0 + 1), Corner(x0 + 1, y0 + 1), fx), fy);
        }

        private static int Wrap(int value, int period) => ((value % period) + period) % period;

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2147483647);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
            }
        }
    }
}
