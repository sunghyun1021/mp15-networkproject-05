using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private Image _iconPanel;
    [SerializeField] private GameObject _countPanel;
    [SerializeField] private TextMeshProUGUI _countText;
    
    private InventoryUIManager _owner;
    private int _index;
    
    
    private void Start()
    {
        
    }

    public void Init(InventoryUIManager owner, int index)
    {
        _owner = owner;
        _index = index;
    }

    public void SetSlotUI(ItemStack itemStack)
    {
        IconDraw iconDraw = _owner.IconDraw;
        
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
}
