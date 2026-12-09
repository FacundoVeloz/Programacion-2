using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Tanks.Complete
{
    public class GameUIHandler : MonoBehaviour
    {
        public GameManager m_GameManager;

        [Header("Start Menu")]
        public RectTransform m_StartMenuRoot;
        public Button m_StartButton;

        [Tooltip("The slot in the UI that can be taken by a player or computer tank")]
        public StartMenuSlot[] m_PlayerSlots;

        public OnScreenButton m_PauseMenuButton;

        private TextMeshProUGUI m_StartButtonText;
        private int m_SlotUsed = 0;

        private PauseMenu m_PauseMenu;
        private InputAction m_PauseAction;

        private CanvasScaler m_CanvasScaler;

        private void Awake()
        {
            Camera cam = GetComponentInParent<Camera>();

            m_CanvasScaler = GetComponentInParent<CanvasScaler>();

            var data = Camera.main.GetUniversalAdditionalCameraData();
            if (!data.cameraStack.Contains(cam))
            {
                data.cameraStack.Add(cam);
            }
        }

        private void Start()
        {
            if (MobileUIControl.Instance != null)
                MobileUIControl.Instance.Hide();

            m_StartButton.onClick.AddListener(StartGame);
            m_StartButton.interactable = false;
            m_StartButtonText = m_StartButton.GetComponentInChildren<TextMeshProUGUI>();
            m_StartButtonText.text = "2 Tanks required";

            m_PauseMenuButton.gameObject.SetActive(false);

            m_PauseMenu = FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
            if (m_PauseMenu != null)
            {
                m_PauseMenu.Init();
                m_PauseAction = InputSystem.actions.FindAction("Pause").Clone();
                var rectTransform = m_PauseMenuButton.GetComponent<RectTransform>();
                rectTransform.SetAsLastSibling();
            }

            var tanksPrefabs =
                new[]
                {
                    m_GameManager.m_Tank1Prefab, m_GameManager.m_Tank2Prefab, m_GameManager.m_Tank3Prefab,
                    m_GameManager.m_Tank4Prefab
                };

            for (int i = 0; i < m_PlayerSlots.Length; ++i)
            {
                var slot = m_PlayerSlots[i];

                slot.SetTankPreview(tanksPrefabs.Length > i ? tanksPrefabs[i] : tanksPrefabs[0]);

                var i1 = i;
                slot.m_AddControlButton.onClick.AddListener(() =>
                {
                    slot.AddTank();
                    m_SlotUsed += 1;

                    bool player1Present = false;
                    for (int j = 0; j < m_PlayerSlots.Length; ++j)
                    {
                        if (i1 == j) continue;

                        if (m_PlayerSlots[j].PlayerControlling == 1)
                            player1Present = true;
                    }

                    if (!player1Present)
                    {
                        slot.SetPlayerControlling(1);
                    }
                    else
                    {
                        slot.SetPlayerControlling(-1);
                    }

                    if (m_SlotUsed >= 2)
                    {
                        m_StartButtonText.text = "Start";
                        m_StartButton.interactable = true;
                    }
                });

                slot.m_OffControlButton.onClick.AddListener(() =>
                {
                    slot.RemoveTank();
                    m_SlotUsed -= 1;

                    if (m_SlotUsed < 2)
                    {
                        m_StartButtonText.text = "2 Tanks required";
                        m_StartButton.interactable = false;
                    }
                });

                slot.m_P1ControlButton.onClick.AddListener(() =>
                {
                    slot.SetPlayerControlling(1);

                    for (int j = 0; j < m_PlayerSlots.Length; ++j)
                    {
                        var localSlot = m_PlayerSlots[j];
                        if (localSlot.IsOpen || localSlot == slot) continue;

                        if (localSlot.PlayerControlling == 1)
                        {
                            localSlot.SetPlayerControlling(-1);
                        }
                    }
                });

                slot.m_P2ControlButton.onClick.AddListener(() =>
                {
                    slot.SetPlayerControlling(2);

                    for (int j = 0; j < m_PlayerSlots.Length; ++j)
                    {
                        var localSlot = m_PlayerSlots[j];
                        if (localSlot.IsOpen || localSlot == slot) continue;

                        if (localSlot.PlayerControlling == 2)
                        {
                            localSlot.SetPlayerControlling(-1);
                        }
                    }
                });

                slot.m_ComputerControlButton.onClick.AddListener(() => { slot.SetPlayerControlling(-1); });
            }
        }

        void StartGame()
        {
            m_StartMenuRoot.gameObject.SetActive(false);

            List<GameManager.PlayerData> playerData = new List<GameManager.PlayerData>();
            foreach (var slot in m_PlayerSlots)
            {
                if (!slot.IsOpen)
                {
                    playerData.Add(new GameManager.PlayerData()
                    {
                        TankColor = slot.m_SlotColor,
                        IsComputer = slot.IsComputer,
                        ControlIndex = slot.PlayerControlling,
                        UsedPrefab = slot.TankPrefab,
                    });
                }
            }

            m_GameManager.StartGame(playerData.ToArray());

            foreach (var slot in m_PlayerSlots)
            {
                Destroy(slot.TankPreview);
            }

            if (MobileUIControl.Instance != null)
                MobileUIControl.Instance.Show();

            if (m_PauseMenu != null)
            {
                m_PauseAction.performed += evt => { TogglePause(); };
                m_PauseAction.Enable();

                m_PauseMenuButton.gameObject.SetActive(true);
            }
        }

        private void TogglePause()
        {
            m_PauseMenu.TogglePause();
        }

        private void Update()
        {
            float ratio = Screen.width / (float)Screen.height;
            m_CanvasScaler.matchWidthOrHeight = ratio > 1.0f ? 1.0f : 0.0f;
        }
    }
}