using UnityEngine;

public class RoadChunkLooper : MonoBehaviour
{
    [Tooltip("Place road chunk transforms in forward order.")]
    public Transform[] chunks;
    public Transform player;
    public float chunkLength = 100f;
    public float recycleBehindDistance = 30f;

    void LateUpdate()
    {
        if (!player || chunks == null || chunks.Length == 0) return;
        for (int i = 0; i < chunks.Length; i++)
        {
            Transform chunk = chunks[i];
            if (!chunk) continue;
            if (player.position.z > chunk.position.z + recycleBehindDistance + chunkLength)
            {
                float furthest = float.MinValue;
                foreach (Transform other in chunks)
                    if (other) furthest = Mathf.Max(furthest, other.position.z);
                chunk.position = new Vector3(chunk.position.x, chunk.position.y, furthest + chunkLength);
            }
        }
    }
}
