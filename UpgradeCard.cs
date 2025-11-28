using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    public TextMeshProUGUI upgradeNameText;
    public TextMeshProUGUI upgradeDescriptionText;
    public Image upgradeIcon;
    private UpgradeData data;

    public void SetUpgradeData(UpgradeData upgrade)
    {
        data = upgrade;
        upgradeNameText.text = upgrade.name;
        upgradeDescriptionText.text = upgrade.description;
        upgradeIcon.sprite = upgrade.upgradeIcon;
      
    }
    public void OnClick()
    {
        GameManager.Instance.ApplyUpgrade(data);
        GameManager.Instance.ClosePanel();
    }
}
