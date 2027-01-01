using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUIManager : SingletonBehaviour<InventoryUIManager>
{
    [SerializeField] private GameObject _inventoryUI;
    [SerializeField] private GameObject _lootBoxUI;
    [SerializeField] private GameObject _deadBoxUI;
    [SerializeField] private IconDraw _iconDraw;
    [SerializeField] private TextMeshProUGUI _inventoryCount;

    private PlayerInventory _inventory;

    public Action<bool> OnPlayerInventoryUIOpen;
    public Action<bool> OnLootBoxUIOpen;
    public Action<bool> OnDeadBoxUIOpen;
    
    public PlayerInventory PlayerInventory;
    public LootBoxInventory LootBoxInventory;
    public DeadBoxInventory DeadBoxInventory;
    
    public IconDraw IconDraw => _iconDraw;
    
    [HideInInspector] public bool IsInventoryOpen;
    [HideInInspector] public bool IsLootBoxOpen;
    [HideInInspector] public bool IsDeadBoxOpen;

    private void Awake()
    {
        SetSingleton();
    }

    private void OnEnable() => BindUIEvents();

    private void Start()
    {
        InActiveUI();
    }
    
    private void OnDisable() => UnbindUIEvents();

    public void OpenInventoryUI()
    {
        IsInventoryOpen = true;
        InputActionManager.Instance.ActivateUIInputAction();
        OnPlayerInventoryUIOpen?.Invoke(IsInventoryOpen);
    }
    
    public void CloseInvnetoryUI()
    {
        IsInventoryOpen = false;
        InputActionManager.Instance.ActivatePlayerInputAction();
        OnPlayerInventoryUIOpen?.Invoke(IsInventoryOpen);
    }

    public void OpenLootBoxUI()
    {
        IsInventoryOpen = true;
        IsLootBoxOpen = true;
        
        OnPlayerInventoryUIOpen?.Invoke(IsInventoryOpen);
        OnLootBoxUIOpen?.Invoke(IsLootBoxOpen);
    }

    public void CloseLootBoxUI()
    {
        IsInventoryOpen = false;
        IsLootBoxOpen = false;
        
        OnPlayerInventoryUIOpen?.Invoke(IsInventoryOpen);
        OnLootBoxUIOpen?.Invoke(IsLootBoxOpen);
    }

    public void OpenDeadBoxUI()
    {
        OnPlayerInventoryUIOpen?.Invoke(!IsInventoryOpen);
        OnDeadBoxUIOpen?.Invoke(!IsDeadBoxOpen);
    }

    private void InActiveUI()
    {   
        _inventoryUI.SetActive(false);
        _lootBoxUI.SetActive(false);
        _deadBoxUI.SetActive(false);
    }

    private void BindUIEvents()
    {
        OnPlayerInventoryUIOpen += OpenPlayerInventoryUIEvent;
        OnLootBoxUIOpen += OpenBindLootBoxUIEvent;
        OnDeadBoxUIOpen += OpenBindDeadBoxUIEvent;
    }

    private void UnbindUIEvents()
    {
        OnPlayerInventoryUIOpen -= OpenPlayerInventoryUIEvent;
        OnLootBoxUIOpen -= OpenBindLootBoxUIEvent;
        OnDeadBoxUIOpen -= OpenBindDeadBoxUIEvent;
    }

    private void OpenPlayerInventoryUIEvent(bool isOpen)
    {
        _inventoryUI.SetActive(isOpen);
    }
    
    private void OpenBindLootBoxUIEvent(bool isOpen)
    {
        _lootBoxUI.SetActive(isOpen);
    }
    
    private void OpenBindDeadBoxUIEvent(bool isOpen)
    {
        _deadBoxUI.SetActive(isOpen);
    }
}
