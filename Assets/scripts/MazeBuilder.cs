using UnityEngine;

namespace RunnerGame
{
    public sealed class MazeBuilder : MonoBehaviour
    {
        public const float CellSize = 1.4f;
        public Bounds Bounds { get; private set; }
        public Vector3 Position(Cell cell, LevelLayout map, float height = 0.35f) =>
            new Vector3((cell.X - (map.Width - 1) * 0.5f) * CellSize, height,
                ((map.Height - 1) * 0.5f - cell.Y) * CellSize);

        private Material wallMaterial, floorMaterial;

        public void Build(LevelLayout map, GameConfig config, LevelTheme theme)
        {
            float width = map.Width * CellSize, depth = map.Height * CellSize;
            Bounds = new Bounds(new Vector3(0f, 0.6f, 0f), new Vector3(width, 1.6f, depth));
            wallMaterial = theme.WallMaterial(config.wallMaterial);
            floorMaterial = theme.FloorMaterial(config.floorMaterial);
            floorMaterial.mainTextureScale = new Vector2(map.Width, map.Height); // one texture tile per cell
            GameObject floor = Block("Floor", new Vector3(0f, -0.15f, 0f), new Vector3(width, 0.3f, depth), floorMaterial);
            floor.tag = "Ground";
            for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
                if (map.IsWall(x, y))
                {
                    // Low, toy-like walls (as tall as the ball) so the near top-down camera
                    // never hides the ball behind a wall.
                    GameObject wall = Block("Wall " + x + "," + y, Position(new Cell(x, y), map, WallHeight * 0.5f),
                        new Vector3(CellSize, WallHeight, CellSize), wallMaterial);
                    // Invisible extra collider height: a hard bounce can never hop the ball over a wall.
                    BoxCollider box = wall.GetComponent<BoxCollider>();
                    box.size = new Vector3(1f, 2f, 1f);
                    box.center = new Vector3(0f, 0.5f, 0f);
                }
        }

        private const float WallHeight = 0.7f;

        // Runtime materials/textures are not freed with the scene: release them explicitly.
        private void OnDestroy()
        {
            foreach (Material material in new[] { wallMaterial, floorMaterial })
            {
                if (material == null) continue;
                Destroy(material.mainTexture);
                Destroy(material);
            }
        }

        private GameObject Block(string label, Vector3 position, Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = label;
            item.transform.SetParent(transform, false);
            item.transform.position = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }
    }
}
