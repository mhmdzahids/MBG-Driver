using UnityEngine;

// Bukan MonoBehaviour — hanya container data
[System.Serializable]
public class ShoppingSessionItem
{
    public ShopItemData itemData;
    public int quantity;
    public int sellerPrice;     // harga yang ditawarkan penjual sesi ini
    public int minimumPrice;    // harga minimum penjual mau terima
    public int agreedPrice;     // harga yang disepakati
    public bool isSettled;      // sudah selesai nego atau belum

    public ShoppingSessionItem(ShopItemData data)
    {
        itemData     = data;
        quantity     = data.GetRandomQuantity();
        sellerPrice  = data.GetSellerPrice();
        minimumPrice = data.GetMinimumPrice();
        agreedPrice  = 0;
        isSettled    = false;
    }

    public int GetTotalPrice() => agreedPrice * quantity;
}