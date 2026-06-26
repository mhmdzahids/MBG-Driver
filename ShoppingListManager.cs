using System.Collections.Generic;
using UnityEngine;

public class ShoppingListManager : MonoBehaviour
{
    public static ShoppingListManager Instance;

    [Header("Item Pool — assign semua item di Inspector")]
    public ShopItemData[] allItems;

    [Header("Session Settings")]
    public int minItemsPerSession = 3;
    public int maxItemsPerSession = 5;

    // List item untuk sesi belanja sekarang
    public List<ShoppingSessionItem> currentSession = new List<ShoppingSessionItem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Dipanggil saat telepon diterima
    public void GenerateShoppingList()
    {
        currentSession.Clear();

        int count = Random.Range(minItemsPerSession, maxItemsPerSession + 1);

        // Shuffle allItems dan ambil sejumlah count
        List<ShopItemData> pool = new List<ShopItemData>(allItems);
        Shuffle(pool);

        for (int i = 0; i < Mathf.Min(count, pool.Count); i++)
        {
            currentSession.Add(new ShoppingSessionItem(pool[i]));
        }

        Debug.Log($"Shopping list generated: {currentSession.Count} items");
        foreach (var item in currentSession)
        {
            Debug.Log($"- {item.itemData.itemName} x{item.quantity} " +
                      $"@ Rp {item.sellerPrice:N0} " +
                      $"(min: Rp {item.minimumPrice:N0})");
        }
    }

    // Ganti GetTotalShoppingCost() di ShoppingListManager.cs
    public int GetEstimatedBudget()
    {
        int total = 0;
        foreach (var item in currentSession)
            total += item.sellerPrice * item.quantity; // pakai sellerPrice
        return total;
    }

    public bool AllItemsSettled()
    {
        foreach (var item in currentSession)
            if (!item.isSettled) return false;
        return true;
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}