using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;

namespace Tanks.Complete
{
    
    [DefaultExecutionOrder(-90)]
    public class MobileUIControl : MonoBehaviour
    {
        public static MobileUIControl Instance { get; private set; }
        
        [Tooltip("If true (the default) the GameObject on which this is will get disabled when not on a mobile platform")]
        public bool AutoDisableOnNonMobilePlatform = true;

        public InputDevice Device => m_Control.control.device;
        
        private OnScreenControl m_Control;

       
        void Awake()
        {
            Instance = this;
            
            m_Control = GetComponentInChildren<OnScreenControl>();
            if (AutoDisableOnNonMobilePlatform && !Application.isMobilePlatform)
            {
                gameObject.SetActive(false);
            }
        }

        public void Show()
        {
           
            if (AutoDisableOnNonMobilePlatform && !Application.isMobilePlatform)
            {
                return;
            }
            
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (AutoDisableOnNonMobilePlatform && !Application.isMobilePlatform)
            {
                return;
            }
            
            gameObject.SetActive(false);
        }
    }
}