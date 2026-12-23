using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FarmingEngine;

public class ObjectiveMarker : MonoBehaviour
{
    public static ObjectiveMarker Instance { get; private set; }

    [Header("UI References")]
    public RectTransform markerRect;
    public Image markerIcon;
    public TextMeshProUGUI distanceText;

    [Header("Settings")]
    public float distanceToShowHighlight = 5f; // Jarak player untuk memunculkan outline objek
    public float edgeBuffer = 50f; // Jarak panah dari pinggir layar

    private Transform targetObject;
    private FarmingEngine.Selectable targetSelectable;
    private Camera mainCamera;
    private float updateTimer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        mainCamera = Camera.main;
        markerRect.gameObject.SetActive(false);
    }

    public void PointTo(Transform target)
    {
        targetObject = target;
        targetSelectable = target ? target.GetComponent<FarmingEngine.Selectable>() : null;
        
        if (target != null)
        {
            markerRect.gameObject.SetActive(true);
        }
    }

    public void Clear()
    {
        if (targetSelectable != null)
            targetSelectable.SetHover(false); // Matikan outline

        targetObject = null;
        targetSelectable = null;
        markerRect.gameObject.SetActive(false);
    }

    void Update()
    {
        if (targetObject == null || mainCamera == null) return;

        // Hitung jarak player ke target
        PlayerCharacter player = PlayerCharacter.GetFirst();
        if (player == null) return;

        float distance = Vector3.Distance(player.transform.position, targetObject.position);
        
        // Tampilkan teks meteran (jarak dikali 1 meter)
        if (distanceText != null)
            distanceText.text = Mathf.RoundToInt(distance) + "m";

        // --- LOGIKA HIGHLIGHT OBJEK ---
        // Jika player sudah dekat, matikan panah UI, dan nyalakan outline objek
        if (distance <= distanceToShowHighlight)
        {
            markerRect.gameObject.SetActive(false);
            if (targetSelectable != null) targetSelectable.SetHover(true); // Nyalakan outline
            return; // Berhenti, tidak perlu update posisi panah
        }
        else
        {
            markerRect.gameObject.SetActive(true);
            if (targetSelectable != null) targetSelectable.SetHover(false); // Matikan outline
        }

        // --- LOGIKA POSISI PANAH DI LAYAR (Genshin/Wuwa Style) ---
        Vector3 screenPos = mainCamera.WorldToScreenPoint(targetObject.position);
        bool isBehind = Vector3.Dot((targetObject.position - mainCamera.transform.position).normalized, mainCamera.transform.forward) < 0;
        
        if (isBehind) 
        {
            // Jika objek ada di belakang kamera, balik posisinya ke seberang layar
            screenPos.x = Screen.width - screenPos.x;
            screenPos.y = Screen.height - screenPos.y;
        }

        // Clamp posisi panah agar tidak keluar dari layar
        float clampedX = Mathf.Clamp(screenPos.x, edgeBuffer, Screen.width - edgeBuffer);
        float clampedY = Mathf.Clamp(screenPos.y, edgeBuffer, Screen.height - edgeBuffer);
        
        // Jika posisi asli di luar layar, baru kita paksa ke pinggir
        if (screenPos.x < 0 || screenPos.x > Screen.width || screenPos.y < 0 || screenPos.y > Screen.height || isBehind)
        {
            screenPos.x = clampedX;
            screenPos.y = clampedY;
        }

        markerRect.position = screenPos;

        // Memutar panah agar selalu mengarah ke target asli
        Vector3 dir = (targetObject.position - player.transform.position).normalized;
        float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        markerIcon.transform.rotation = Quaternion.Euler(0, 0, -angle); // Sesuaikan rotasi panah
    }
}