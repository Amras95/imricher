using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("Display de puntos")]
    public TextMeshProUGUI pointsText;

    void OnEnable()
    {
        UpdatePointsDisplay();
    }

    public void UpdatePointsDisplay()
    {
        if (pointsText != null && PlayerData.Instance != null)
            pointsText.text = PlayerData.Instance.TotalPoints.ToString("N0") + " pts";
    }

    // Estos métodos van en los botones de la Tienda
    public void OnBuyStarter()  { IAPManager.Instance.BuyStarter();  UpdatePointsDisplay(); }
    public void OnBuyPopular()  { IAPManager.Instance.BuyPopular();  UpdatePointsDisplay(); }
    public void OnBuyElite()    { IAPManager.Instance.BuyElite();    UpdatePointsDisplay(); }
    public void OnBuyDiamond()  { IAPManager.Instance.BuyDiamond();  UpdatePointsDisplay(); }
}