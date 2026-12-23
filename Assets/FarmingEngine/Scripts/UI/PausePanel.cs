using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FarmingEngine
{
    public class PausePanel : UISlotPanel
    {
        [Header("Pause Panel")]
        public Image speaker_btn;
        public Sprite speaker_on;
        public Sprite speaker_off;

        private static PausePanel _instance;

        protected override void Awake()
        {
            base.Awake();
            _instance = this;
        }

        protected override void Start()
        {
            base.Start();

        }

        protected override void Update()
        {
            base.Update();

            if(speaker_btn != null)
                speaker_btn.sprite = PlayerData.Get().master_volume > 0.1f ? speaker_on : speaker_off;

        }

        public override void Hide(bool instant = false)
        {
            base.Hide(instant);

        }

        public void OnClickSave()
        {
            TheGame.Get().Save();
        }

        public void OnClickMainMenu()
        {
            StartCoroutine(MainMenuRoutine());
        }

        private IEnumerator MainMenuRoutine()
        {
            BlackPanel.Get().Show();

            yield return new WaitForSeconds(1f);

            TheGame.GoToScene("MainMenu");
        }

        /*
        public void OnClickLoad()
        {
            if (PlayerData.HasLastSave())
                StartCoroutine(LoadRoutine());
            else
                StartCoroutine(NewRoutine());
        }*/

        public void OnClickExit()
        {
            TheGame.Get().Save(); // simpan dulu sebelum keluar total, opsional tapi disaranin
            Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // biar bisa dites di Editor
        #endif
        }

        public void OnClickNew()
        {
            StartCoroutine(NewRoutine());
        }

        private IEnumerator LoadRoutine()
        {
            BlackPanel.Get().Show();

            yield return new WaitForSeconds(1f);

            TheGame.Load();
        }

        private IEnumerator NewRoutine()
        {
            BlackPanel.Get().Show();

            yield return new WaitForSeconds(1f);

            TheGame.NewGame();
        }

        public void OnClickMusicToggle()
        {
            PlayerData.Get().master_volume = PlayerData.Get().master_volume > 0.1f ? 0f : 1f;
            TheAudio.Get().RefreshVolume();
        }
        public void OnClickOpenSettings()
        {
            // Panggil SettingsPanel untuk muncul
            if (SettingsPanel.Get() != null)
            {
                SettingsPanel.Get().Show();
            }
            else
            {
                Debug.LogError("SettingsPanel tidak ditemukan di scene!");
            }
        }

        public static PausePanel Get()
        {
            return _instance;
        }
    }

}
