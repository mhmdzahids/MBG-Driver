using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItem", menuName = "MBG/Shop Item")]
public class ShopItemData : ScriptableObject
{
    [Header("Item Info")]
    public string itemName = "Ayam";
    public Sprite itemIcon;
    public string unit = "kg";

    [Header("Pricing")]
    public int basePrice = 25000;
    public int priceVariance = 3000;   // harga penjual = basePrice ± variance
    public int minimumVariance = 5000; // harga minimum = basePrice - minimumVariance ± random

    [Header("Quantity")]
    public int minQuantity = 1;
    public int maxQuantity = 3;

    // Generate harga penjual saat sesi belanja dimulai
    public int GetSellerPrice()
    {
        return basePrice + Random.Range(-priceVariance, priceVariance + 1);
    }

    // Generate harga minimum — selalu di bawah harga penjual
    public int GetMinimumPrice()
    {
        int min = basePrice - Random.Range(minimumVariance / 2, minimumVariance + 1);
        return Mathf.Max(min, 1000); // tidak boleh kurang dari 1000
    }

    public int GetRandomQuantity()
    {
        return Random.Range(minQuantity, maxQuantity + 1);
    }
}