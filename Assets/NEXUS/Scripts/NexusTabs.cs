
using UnityEngine;

namespace NexusInternal
{
    public class NexusTabs : MonoBehaviour
    {
        public enum Tab
        {
            AIM,
            VISUALS,
            FOV,
            CONFIG
        }

        public Tab currentTab = Tab.AIM;

        public void SelectTab(int index)
        {
            currentTab = (Tab)index;
        }
    }
}
