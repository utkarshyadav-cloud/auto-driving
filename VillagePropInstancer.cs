using UnityEngine;

// Simple GPU-instanced prop scatterer for distant trees, rocks and poles.
// Use low-poly prefabs and enable GPU Instancing on their materials.
public class VillagePropInstancer : MonoBehaviour
{
    public Mesh mesh;
    public Material material;
    public int instanceCount = 250;
    public Vector2 area = new Vector2(90f, 400f);
    public float minScale = 0.8f;
    public float maxScale = 1.5f;
    public int seed = 1234;

    Matrix4x4[] matrices;
    const int BatchSize = 1023;

    void Start()
    {
        if (!mesh || !material) return;
        Random.InitState(seed);
        matrices = new Matrix4x4[instanceCount];
        for (int i = 0; i < instanceCount; i++)
        {
            float side = Random.value < 0.5f ? -1f : 1f;
            Vector3 p = transform.position + new Vector3(
                side * Random.Range(12f, area.x * 0.5f),
                0f,
                Random.Range(-area.y * 0.5f, area.y * 0.5f));
            float s = Random.Range(minScale, maxScale);
            Quaternion r = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            matrices[i] = Matrix4x4.TRS(p, r, Vector3.one * s);
        }
    }

    void Update()
    {
        if (!mesh || !material || matrices == null) return;
        for (int start = 0; start < matrices.Length; start += BatchSize)
        {
            int count = Mathf.Min(BatchSize, matrices.Length - start);
            Matrix4x4[] batch = new Matrix4x4[count];
            System.Array.Copy(matrices, start, batch, 0, count);
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, count);
        }
    }
}
