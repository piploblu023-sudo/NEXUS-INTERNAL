
using UnityEngine;

namespace NexusInternal
{
    public class NexusMenu : MonoBehaviour
    {
        private bool menuOpen = true;

        private void OnGUI()
        {
            if (NexusSettings.Instance == null)
                return;

            GUI.color = new Color(0.65f, 0.4f, 1f);

            if (GUI.Button(
                new Rect(15, 20, 130, 45),
                "NEXUS"))
            {
                menuOpen = !menuOpen;
            }

            if (!menuOpen)
                return;

            GUI.Box(
                new Rect(15, 75, 280, 300),
                "NEXUS INTERNAL");

            GUI.color = Color.white;

            NexusSettings s = NexusSettings.Instance;

            s.aimEnabled = GUI.Toggle(
                new Rect(30, 115, 240, 30),
                s.aimEnabled,
                "Aim System");

            s.showFov = GUI.Toggle(
                new Rect(30, 150, 240, 30),
                s.showFov,
                "Show FOV");

            GUI.Label(
                new Rect(30, 190, 240, 25),
                "FOV Radius: " + s.fovRadius);

            s.fovRadius = GUI.HorizontalSlider(
                new Rect(30, 220, 230, 25),
                s.fovRadius, 20f, 300f);

            GUI.Label(
                new Rect(30, 255, 240, 25),
                "Distance: " + s.aimDistance);

            s.aimDistance = GUI.HorizontalSlider(
                new Rect(30, 285, 230, 25),
                s.aimDistance, 10f, 300f);
        }
    }
}
