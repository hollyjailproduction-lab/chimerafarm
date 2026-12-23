using UnityEngine;
using UnityEngine.UI;
using FarmingEngine;

public class TimeClockUI : MonoBehaviour
{
    public Text day_txt;
    public Text time_txt;
    public Image clock_fill;

    [Header("Clock Settings")]
    [Tooltip("Jam mulai siang/hari terang (default 6)")]
    public float day_start_hour = 6f;

    void Start()
    {
        // Pastikan radial 360 dan searah jarum jam
        if (clock_fill != null)
        {
            clock_fill.type = Image.Type.Filled;
            clock_fill.fillMethod = Image.FillMethod.Radial360;
            clock_fill.fillOrigin = (int)Image.Origin360.Left; // Jam 9 = 06:00
            clock_fill.fillClockwise = true;
        }
    }

    void Update()
    {
        PlayerData pdata = PlayerData.Get();
        int time_hours = Mathf.FloorToInt(pdata.day_time);
        int time_minutes = Mathf.FloorToInt((pdata.day_time * 60f) % 60f);

        day_txt.text = "DAY " + pdata.day;
        time_txt.text = time_hours + ":" + time_minutes.ToString("00");

        if (clock_fill != null)
        {
            // Normalisasi 24 jam mulai dari jam 06:00
            float normalized = Mathf.Repeat(pdata.day_time - day_start_hour, 24f) / 24f;
            clock_fill.fillAmount = normalized;
        }
    }
}