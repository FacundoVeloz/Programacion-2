using TMPro;
using UnityEngine;

namespace Tanks.Complete
{
    public class MessageTextReference : MonoBehaviour
    {
        public TextMeshProUGUI Text => GetComponent<TextMeshProUGUI>();
    }
}