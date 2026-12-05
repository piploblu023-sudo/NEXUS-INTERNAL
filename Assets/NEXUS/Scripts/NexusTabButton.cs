
using UnityEngine;
using UnityEngine.UI;

namespace NexusInternal
{
    [RequireComponent(typeof(Button))]
    public class NexusTabButton : MonoBehaviour
    {
        public NexusTabs tabs;
        public int tabIndex;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(
                () => tabs.SelectTab(tabIndex)
            );
        }
    }
}
