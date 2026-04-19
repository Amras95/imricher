using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    public static IAPManager Instance;

    // IDs de los productos
    const string PACK_STARTER  = "pack_starter";   // 100 pts - $0.99
    const string PACK_POPULAR  = "pack_popular";   // 500 pts - $3.99
    const string PACK_ELITE    = "pack_elite";     // 1200 pts - $7.99
    const string PACK_DIAMOND  = "pack_diamond";   // 3000 pts - $14.99

    IStoreController storeController;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        InitializePurchasing();
    }

    void InitializePurchasing()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(PACK_STARTER, ProductType.Consumable);
        builder.AddProduct(PACK_POPULAR, ProductType.Consumable);
        builder.AddProduct(PACK_ELITE,   ProductType.Consumable);
        builder.AddProduct(PACK_DIAMOND, ProductType.Consumable);

        UnityPurchasing.Initialize(this, builder);
    }

    // Métodos públicos para llamar desde los botones
    public void BuyStarter()  => BuyProduct(PACK_STARTER);
    public void BuyPopular()  => BuyProduct(PACK_POPULAR);
    public void BuyElite()    => BuyProduct(PACK_ELITE);
    public void BuyDiamond()  => BuyProduct(PACK_DIAMOND);

    void BuyProduct(string productId)
    {
        if (storeController != null)
            storeController.InitiatePurchase(productId);
        else
            Debug.LogWarning("Store no inicializada.");
    }

    // Callbacks de Unity IAP
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        storeController = controller;
        Debug.Log("IAP inicializado correctamente.");
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        switch (args.purchasedProduct.definition.id)
        {
            case PACK_STARTER: PlayerData.Instance.AddPoints(100);  break;
            case PACK_POPULAR: PlayerData.Instance.AddPoints(500);  break;
            case PACK_ELITE:   PlayerData.Instance.AddPoints(1200); break;
            case PACK_DIAMOND: PlayerData.Instance.AddPoints(3000); break;
        }

        return PurchaseProcessingResult.Complete;
    }

    public void OnInitializeFailed(InitializationFailureReason error) =>
        Debug.LogError($"IAP Init fallido: {error}");

    public void OnInitializeFailed(InitializationFailureReason error, string message) =>
        Debug.LogError($"IAP Init fallido: {error} - {message}");

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription) =>
        Debug.LogWarning($"Compra fallida: {product.definition.id} - {failureDescription.reason}");

    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) =>
        Debug.LogWarning($"Compra fallida: {product.definition.id} - {reason}");
}
