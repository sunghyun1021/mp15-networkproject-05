using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private InventoryBase _owner;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _iconPanel;
    [SerializeField] private GameObject _countPanel;
    [SerializeField] private TextMeshProUGUI _countText;
    
    private int _index;

    public void Init(InventoryBase inventory, int index)
    {
        _owner = inventory;
        _index = index;
    }

    public void SetSlotUI(ItemStack itemStack)
    {
        IconDraw iconDraw = InventoryUIManager.Instance.IconDraw;
        
        if (itemStack.IsEmpty())
        {
            _icon.sprite = null;
            _icon.enabled = false;
            _iconPanel.color = iconDraw.GetGradeColor(ItemGrade.Normal);
            _countPanel.SetActive(false);

            return;
        }

        _icon.enabled = true;
        _icon.sprite = iconDraw.GetIcon(itemStack.ItemType);
        _iconPanel.color = iconDraw.GetGradeColor(itemStack.ItemGrade);

        if (itemStack.Amount > 1)
        {
            _countPanel.SetActive(true);
            _countText.text = itemStack.Amount.ToString();
        }
        else
        {
            _countPanel.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right) return;
        
        Debug.Log($"보내는 인벤토리 : {_owner.InventoryType.name} / 보내는 칸 인덱스 : {_index}");        
        
        _owner.TryMoveItem(_index);
    }
}
