
using UnityEngine;

namespace NexusInternal
{
    public class NexusSettings : MonoBehaviour
    {
        public static NexusSettings Instance;

        [Header("Interface")]
        public bool menuEnabled = true;
        public bool showFov = true;

        [Header("Aim Configuration")]
        public float fovRadius = 120f;
        public float aimDistance = 100f;

        [Range(0, 2)]
        public int targetBone = 0;

        public bool aimEnabled = false;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            DontDestroyOnLoad(gameObject);
        }
    }
}
