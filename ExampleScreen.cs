using GorillaComputer.Behaviours;
using GorillaComputer.Models;
using System.Text;
using UnityEngine;

namespace MonkeOSTemplate
{
    /// <summary>
    /// Example MonkeOS custom screen.
    /// Any MonoBehaviour inheriting ComputerScreen with [ComputerCustomScreen]
    /// (in an assembly marked [assembly: ComputerScannable]) is automatically
    /// discovered and added to MonkeOS and the Computer Interface (CI) theme.
    /// </summary>
    [ComputerCustomScreen]
    public class ExampleScreen : ComputerScreen
    {
        private static readonly string[] Modes = ["Normal", "Fast", "Turbo"];

        private bool _featureEnabled = true;
        private int _modeIndex;

        // Shown in the MonkeOS sidebar and CI menu.
        public override string Title => "My Mod";

        // Shown in the footer / summary area when this screen is open.
        public override string Summary => "[1] Toggle Feature | [2] Cycle Mode\n[3] Reset Settings";

        private void Awake()
        {
            _featureEnabled = PlayerPrefs.GetInt("MyMod_Enabled", 1) == 1;
            _modeIndex = Mathf.Clamp(PlayerPrefs.GetInt("MyMod_Mode", 0), 0, Modes.Length - 1);
        }

        // Return the rich-text content rendered on the monitor.
        public override string GetContent()
        {
            StringBuilder sb = new();
            string ToggleStr(bool on) => on ? "<color=#9be68a>[ON]</color>" : "<color=#FF4444>[OFF]</color>";

            sb.AppendLine("<color=#ed6540>My Mod Settings</color>").AppendLine();
            sb.AppendLine($"  [1] Feature:  {ToggleStr(_featureEnabled)}");
            sb.AppendLine($"  [2] Mode:     <color=#66CCFF>{Modes[_modeIndex]}</color>");
            sb.AppendLine("  [3] Reset to Defaults");
            sb.AppendLine();
            sb.AppendLine("Settings are saved automatically.");

            return sb.ToString();
        }

        // Called whenever the user navigates onto this page.
        public override void OnScreenShow()
        {
            UpdateScreen();
        }

        // Called whenever the user presses a key while this page is active.
        public override void ProcessScreen(KeyBinding key)
        {
            switch (key)
            {
                case KeyBinding.one:
                    _featureEnabled = !_featureEnabled;
                    PlayerPrefs.SetInt("MyMod_Enabled", _featureEnabled ? 1 : 0);
                    PlayerPrefs.Save();
                    UpdateScreen();
                    break;

                case KeyBinding.two:
                    _modeIndex = (_modeIndex + 1) % Modes.Length;
                    PlayerPrefs.SetInt("MyMod_Mode", _modeIndex);
                    PlayerPrefs.Save();
                    UpdateScreen();
                    break;

                case KeyBinding.three:
                    _featureEnabled = true;
                    _modeIndex = 0;
                    PlayerPrefs.SetInt("MyMod_Enabled", 1);
                    PlayerPrefs.SetInt("MyMod_Mode", 0);
                    PlayerPrefs.Save();
                    UpdateScreen();
                    break;
            }
        }
    }
}
