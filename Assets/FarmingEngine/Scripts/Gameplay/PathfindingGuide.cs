using UnityEngine;
using UnityEngine.AI; // Wajib untuk NavMesh
using FarmingEngine;

public class PathfindingGuide : MonoBehaviour
{
    public Transform targetDestination;
    public LineRenderer lineRenderer;
    public float updateInterval = 0.5f; // Update tiap 0.5 detik biar gak berat

    private float timer;
    private NavMeshPath path;

    void Start()
    {
        path = new NavMeshPath();
        lineRenderer.enabled = false;
    }

    void Update()
    {
        if (targetDestination == null) return;

        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            UpdatePath();
        }
    }

    void UpdatePath()
    {
        PlayerCharacter player = PlayerCharacter.GetFirst();
        if (player == null) return;

        // 1. Hitung rute dari Player ke Target menggunakan NavMesh
        bool foundPath = NavMesh.CalculatePath(player.transform.position, targetDestination.position, NavMesh.AllAreas, path);

        if (foundPath && path.corners.Length > 1)
        {
            lineRenderer.enabled = true;
            
            // 2. Tarik garis melewati setiap tikungan (corner) jalur
            lineRenderer.positionCount = path.corners.Length;
            
            for (int i = 0; i < path.corners.Length; i++)
            {
                // Tambahkan sedikit tinggi (Y+0.1) agar garis tidak tenggelam ke tanah
                Vector3 pos = path.corners[i];
                pos.y += 0.1f; 
                lineRenderer.SetPosition(i, pos);
            }
        }
        else
        {
            // Jika tidak ada jalan (misal target di seberang jurang), matikan garis
            lineRenderer.enabled = false;
        }
    }
}