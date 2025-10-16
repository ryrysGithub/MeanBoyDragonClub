using UnityEngine;

public class GridDrawerGameView : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridSize = 10;           // Number of cells along X and Z
    public float gridSpacing = 1f;      // Distance between lines
    public Vector3 gridOrigin = Vector3.zero; // Where the grid starts
    public Color lineColor = Color.white;
    public float lineWidth = 0.05f;

    [Header("Line Renderer Settings")]
    public Material lineMaterial;       // Assign a simple unlit material

    private void Start()
    {
        DrawGrid();
    }

    private void DrawGrid()
    {
        // Draw vertical lines (along Z)
        for (int x = 0; x <= gridSize; x++)
        {
            CreateLine(
                gridOrigin + new Vector3(x * gridSpacing, 0f, 0f),
                gridOrigin + new Vector3(x * gridSpacing, 0f, gridSize * gridSpacing),
                "LineX_" + x
            );
        }

        // Draw horizontal lines (along X)
        for (int z = 0; z <= gridSize; z++)
        {
            CreateLine(
                gridOrigin + new Vector3(0f, 0f, z * gridSpacing),
                gridOrigin + new Vector3(gridSize * gridSpacing, 0f, z * gridSpacing),
                "LineZ_" + z
            );
        }
    }

    private void CreateLine(Vector3 start, Vector3 end, string name)
    {
        GameObject lineObj = new GameObject(name);
        lineObj.transform.parent = transform;

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = lineMaterial != null ? lineMaterial : new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.useWorldSpace = true;
    }
}




