using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FarmingEngine
{
    public class TheRender : MonoBehaviour
    {
        [Header("Sunset Tint")]
        public Color day_light_color = Color.white;
        public Color sunset_color = new Color(1f, 0.55f, 0.25f, 1f); // Oren
        public Color night_light_color = new Color(0.55f, 0.65f, 0.9f, 1f); // Biru malam
        public float sunset_window_hours = 3f; // 3 jam sebelum gelap (15:00-18:00)
        public float sunrise_window_hours = 1.5f; // 1.5 jam setelah terang (06:00-07:30)

        private Light dir_light;
        private Quaternion start_rot;
        private float update_timer = 0f;

        void Start()
        {
            GameData gdata = GameData.Get();
            bool is_night = TheGame.Get().IsNight();
            dir_light = GetDirectionalLight();

            float target = is_night ? gdata.night_light_ambient_intensity : gdata.day_light_ambient_intensity;
            float light_angle = PlayerData.Get().day_time * 360f / 24f;
            RenderSettings.ambientIntensity = target;
            if (dir_light != null && dir_light.type == LightType.Directional)
            {
                start_rot = dir_light.transform.rotation;
                dir_light.intensity = is_night ? gdata.night_light_dir_intensity : gdata.day_light_dir_intensity;
                dir_light.shadowStrength = is_night ? 0f : 1f;
                if (gdata.rotate_shadows)
                    dir_light.transform.rotation = Quaternion.Euler(0f, light_angle + 180f, 0f) * start_rot;
            }
        }

        void Update()
        {
            GameData gdata = GameData.Get();
            PlayerData pdata = PlayerData.Get();
            bool is_night = TheGame.Get().IsNight();
            float light_mult = GetLightMult();

            float target = is_night ? gdata.night_light_ambient_intensity : gdata.day_light_ambient_intensity;
            float light_angle = pdata.day_time * 360f / 24f;

            // Ambient intensity
            RenderSettings.ambientIntensity = Mathf.MoveTowards(RenderSettings.ambientIntensity, target * light_mult, 0.2f * Time.deltaTime);

            // Hitung faktor sunset/sunrise
            float sunset_factor = GetSunsetFactor(pdata.day_time, gdata.start_day_time, gdata.end_day_time);

            if (dir_light != null && dir_light.type == LightType.Directional)
            {
                float dtarget = is_night ? gdata.night_light_dir_intensity : gdata.day_light_dir_intensity;
                dir_light.intensity = Mathf.MoveTowards(dir_light.intensity, dtarget * light_mult, gdata.light_update_speed * Time.deltaTime);
                dir_light.shadowStrength = Mathf.MoveTowards(dir_light.shadowStrength, is_night ? 0f : 1f, 0.2f * Time.deltaTime);

                // Warna cahaya directional
                Color target_color;
                if (is_night)
                {
                    target_color = night_light_color;
                }
                else
                {
                    target_color = Color.Lerp(day_light_color, sunset_color, sunset_factor);
                }
                dir_light.color = Color.Lerp(dir_light.color, target_color, 2f * Time.deltaTime);

                if (gdata.rotate_shadows)
                    dir_light.transform.rotation = Quaternion.Euler(0f, light_angle + 180f, 0f) * start_rot;
            }

            // Opsional: tint ambient color (hanya terlihat jika Ambient Mode = Flat/Color atau Trilight)
            Color ambient_target = is_night
                ? night_light_color * gdata.night_light_ambient_intensity
                : Color.Lerp(day_light_color, sunset_color, sunset_factor) * gdata.day_light_ambient_intensity;
            RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, ambient_target, 2f * Time.deltaTime);

            update_timer += Time.deltaTime;
            if (update_timer > GameData.Get().optim_refresh_rate)
            {
                update_timer = 0f;
                SlowUpdate();
            }
        }

        float GetSunsetFactor(float hour, float start, float end)
        {
            // Kasus normal: siang dari start ke end (misal 6 ke 18)
            if (start < end)
            {
                // Sunrise (awal hari)
                if (hour >= start && hour < start + sunrise_window_hours)
                    return 1f - (hour - start) / sunrise_window_hours;

                // Sunset (menjelang malam)
                if (hour >= end - sunset_window_hours && hour < end)
                    return (hour - (end - sunset_window_hours)) / sunset_window_hours;
            }
            else
            {
                // Kalau start > end (misal terang dari 20 malam sampai 6 pagi)
                if (hour >= start && hour < start + sunrise_window_hours)
                    return 1f - (hour - start) / sunrise_window_hours;
                if (hour >= end - sunset_window_hours && hour < end)
                    return (hour - (end - sunset_window_hours)) / sunset_window_hours;
            }
            return 0f;
        }

        void SlowUpdate()
        {
            Vector3 center_pos = TheCamera.Get().GetTargetPosOffsetFace(GameData.Get().optim_facing_offset);
            float dist_mult = GameData.Get().optim_distance_multiplier;
            bool turn_off_obj = GameData.Get().optim_turn_off_gameobjects;
            List<Selectable> selectables = Selectable.GetAll();

            foreach (Selectable select in selectables)
            {
                float dist = (select.GetPosition() - center_pos).magnitude;
                select.SetActive(dist < select.active_range * dist_mult, turn_off_obj);
            }
        }

        public Light GetDirectionalLight()
        {
            foreach (Light light in FindObjectsOfType<Light>())
            {
                if (light.type == LightType.Directional)
                    return light;
            }
            return null;
        }

        public float GetLightMult()
        {
            if (WeatherSystem.Get())
                return WeatherSystem.Get().GetLightMult();
            return 1f;
        }
    }
}