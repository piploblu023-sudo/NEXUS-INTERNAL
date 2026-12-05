
using UnityEngine;

namespace NexusInternal
{
    public class NexusFovDisplay : MonoBehaviour
    {
        public NexusSettings settings;
        public Color circleColor = Color.magenta;
        public int segments = 100;

        private void OnGUI()
        {
            if (settings == null ||
                !settings.showFov)
                return;

            float radius = settings.fovRadius;
            Vector2 center = new Vector2(
                Screen.width / 2f,
                Screen.height / 2f
            );

            DrawCircle(center, radius);
        }

        private void DrawCircle(Vector2 center, float radius)
        {
            float angleStep = 360f / segments;

            for (int i = 0; i < segments; i++)
            {
                float a1 = i * angleStep * Mathf.Deg2Rad;
                float a2 = (i + 1) * angleStep * Mathf.Deg2Rad;

                Vector2 p1 = center + new Vector2(
                    Mathf.Cos(a1), Mathf.Sin(a1)) * radius;

                Vector2 p2 = center + new Vector2(
                    Mathf.Cos(a2), Mathf.Sin(a2)) * radius;

                DrawLine(p1, p2, circleColor, 2f);
            }
        }

        private void DrawLine(
            Vector2 a, Vector2 b,
            Color color, float width)
        {
            Matrix4x4 matrix = GUI.matrix;
            Color oldColor = GUI.color;

            Vector2 delta = b - a;
            float angle = Mathf.Atan2(
                delta.y, delta.x) * Mathf.Rad2Deg;

            GUI.color = color;
            GUIUtility.RotateAroundPivot(angle, a);

            GUI.DrawTexture(
                new Rect(a.x, a.y, delta.magnitude, width),
                Texture2D.whiteTexture
            );

            GUI.matrix = matrix;
            GUI.color = oldColor;
        }
    }
}
