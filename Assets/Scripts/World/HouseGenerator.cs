using UnityEngine;

namespace SevenFloorsHorror.World
{
    /// <summary>
    /// Generates the procedural architectural shell of the 7-floor house.
    /// Floor 7 is the top floor where the player begins imprisoned.
    /// </summary>
    public class HouseGenerator : MonoBehaviour
    {
        [Header("House Dimensions")]
        public int TotalFloors = 7;
        public float FloorWidth = 22f;
        public float FloorDepth = 22f;
        public float FloorHeight = 5.4f; // Slightly above 5m max player height
        public float WallThickness = 0.4f;

        [Header("Optional Materials")]
        public Material FloorMaterial;
        public Material WallMaterial;

        public Vector3 GetFloorCenter(int floorNumber)
        {
            int idx = Mathf.Clamp(floorNumber - 1, 0, TotalFloors - 1);
            return new Vector3(0f, idx * FloorHeight, 0f);
        }

        [ContextMenu("Build 7-Floor Structure")]
        public void BuildSevenFloors()
        {
            for (int f = 1; f <= TotalFloors; f++)
            {
                string floorName = $"Floor_{f}";
                if (transform.Find(floorName) != null) continue;

                GameObject floorRoot = new GameObject(floorName);
                floorRoot.transform.SetParent(transform, false);
                float baseY = (f - 1) * FloorHeight;
                floorRoot.transform.localPosition = new Vector3(0f, baseY, 0f);

                // Floor slab
                CreateBox(floorRoot.transform, "FloorSlab",
                    new Vector3(0f, -0.2f, 0f),
                    new Vector3(FloorWidth, 0.4f, FloorDepth),
                    FloorMaterial, new Color(0.16f, 0.14f, 0.15f));

                // Ceiling slab (for Floor 7 top roof)
                if (f == TotalFloors)
                {
                    CreateBox(floorRoot.transform, "RoofSlab",
                        new Vector3(0f, FloorHeight, 0f),
                        new Vector3(FloorWidth, 0.4f, FloorDepth),
                        WallMaterial, new Color(0.11f, 0.10f, 0.12f));
                }

                // 4 Outer walls
                CreateBox(floorRoot.transform, "Wall_North",
                    new Vector3(0f, FloorHeight * 0.5f, FloorDepth * 0.5f),
                    new Vector3(FloorWidth, FloorHeight, WallThickness),
                    WallMaterial, new Color(0.22f, 0.19f, 0.21f));

                CreateBox(floorRoot.transform, "Wall_South",
                    new Vector3(0f, FloorHeight * 0.5f, -FloorDepth * 0.5f),
                    new Vector3(FloorWidth, FloorHeight, WallThickness),
                    WallMaterial, new Color(0.22f, 0.19f, 0.21f));

                CreateBox(floorRoot.transform, "Wall_East",
                    new Vector3(FloorWidth * 0.5f, FloorHeight * 0.5f, 0f),
                    new Vector3(WallThickness, FloorHeight, FloorDepth),
                    WallMaterial, new Color(0.20f, 0.17f, 0.19f));

                CreateBox(floorRoot.transform, "Wall_West",
                    new Vector3(-FloorWidth * 0.5f, FloorHeight * 0.5f, 0f),
                    new Vector3(WallThickness, FloorHeight, FloorDepth),
                    WallMaterial, new Color(0.20f, 0.17f, 0.19f));
            }
        }

        private GameObject CreateBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, Color fallbackColor)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;

            var rend = go.GetComponent<Renderer>();
            if (rend != null)
            {
                if (mat != null)
                    rend.sharedMaterial = mat;
                else
                    rend.sharedMaterial = CreateSimpleMaterial(fallbackColor);
            }
            return go;
        }

        private Material CreateSimpleMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Diffuse");
            var m = new Material(shader);
            m.color = color;
            return m;
        }
    }
}
