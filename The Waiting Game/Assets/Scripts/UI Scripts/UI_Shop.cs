using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class UI_Shop : MonoBehaviour
{
    public Transform container;
    public Transform shopItemTemplate;

    public MoneyManager moneyManager;
    [HideInInspector] public Button buyButton;

    [Header("Grid Settings")]
    public float itemWidth = 120f;
    public float itemHeight = 120f;
    public int itemsPerRow = 2;

    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private RawImage itemImage;

    [HideInInspector] public ShopItemUI shopItemUI;

    [SerializeField] private Item.ItemType categoryToDisplay;

    [SerializeField] private GridPlacementSystem gridPlacementSystem;

    [SerializeField] private SoundFeedback soundFeedback;

    public event EventHandler<Item> OnItemSelected;


    private void Awake()
    {
        if (shopItemTemplate == null)
            shopItemTemplate = container.Find("ShopItemTemplate");

        // Keep the original template from appearing or receiving pointer events.
        if (shopItemTemplate != null)
            shopItemTemplate.gameObject.SetActive(false);

        if (moneyManager == null)
            moneyManager = FindAnyObjectByType<MoneyManager>();

        if (gridPlacementSystem == null)
            gridPlacementSystem = FindAnyObjectByType<GridPlacementSystem>();
    }

    private void Start()
    {

        // Open to chairs by default
        // Open to chairs by default
        ShowCategory(categoryToDisplay); // Refresh the shop UI to show the purchased state

        Debug.Log("Container is: " + container?.name);
    }

    public void ShowCategory(Item.ItemType itemType)
    {
        // Remove old buttons.
        foreach (Transform child in container)
        {
            if (child == shopItemTemplate)
                continue;

            Destroy(child.gameObject);
        }

        int positionIndex = 0;

        foreach (Item item in GameAssets.instance.shopItems)
        {
            // Skip invalid entries.
            if (item == null)
            {
                Debug.LogError("A NULL item was found in GameAssets.shopItems!");
                continue;
            }

            // Load saved purchase state before generating UI.
            item.isPurchased = PlayerPrefs.GetInt(item.itemName, 0) == 1;

            if (item.itemType == itemType)
            {
                CreateItemButton(item, positionIndex);
                positionIndex++;
            }
        }
    }

    public void Purchase(Item item)
    {
        item.isPurchased = PlayerPrefs.GetInt(item.itemName, 0) == 1; // Load purchase state 

        if (!item.isPurchased && moneyManager.money >= item.price)
        {
            moneyManager.money -= item.price;
            item.isPurchased = true;
            PlayerPrefs.SetInt(item.itemName, 1); // Save purchase state
            Debug.Log(item.itemName + " was purchased for $" + item.price);
            moneyManager.UpdateMoneyText();
            soundFeedback.PlaySound(SoundType.Purchase);
            ShowCategory(categoryToDisplay); // Refresh the shop UI to show the purchased state
        }
        else if (!item.isPurchased && moneyManager.money < item.price)
        {
            soundFeedback.PlaySound(SoundType.WrongPlacement);
            Debug.Log("Insufficient funds");
        }
        else if (item.isPurchased && !item.isCosmetic)
        {
            soundFeedback.PlaySound(SoundType.Click);
            gridPlacementSystem.StartPlacement(item);
        }
    }


    public void DisplayItemInfo(Item item)
    {
        if (item == null)
        {
            Debug.LogError("DisplayItemInfo received a NULL Item!");
            return;
        }

        if (itemNameText == null)
            Debug.LogError("itemNameText is not assigned!");

        if (priceText == null)
            Debug.LogError("priceText is not assigned!");

        if (descriptionText == null)
            Debug.LogError("descriptionText is not assigned!");

        if (itemImage == null)
            Debug.LogError("itemImage is not assigned!");

        if (itemNameText != null)
            itemNameText.text = item.itemName;

        if (priceText != null)
            priceText.text = "$" + item.price;

        if (descriptionText != null)
            descriptionText.text = item.description;


        SelectedItem(item);
    }

    private void SelectedItem(Item item)
    {
        OnItemSelected?.Invoke(this, item);
    }

    private void CreateItemButton(Item item, int positionIndex)
    {
        if (item == null)
            return;

        Transform shopItemTransform =
            Instantiate(shopItemTemplate, container);

        RectTransform shopItemRectTransform =
            shopItemTransform.GetComponent<RectTransform>();

        int column = positionIndex % itemsPerRow;
        int row = positionIndex / itemsPerRow;

        shopItemRectTransform.anchoredPosition =
            new Vector2(column * itemWidth, -row * itemHeight);

        ShopItemUI shopItemUI =
            shopItemTransform.GetComponentInChildren<ShopItemUI>(true);

        if (shopItemUI == null)
        {
            Debug.LogError("ShopItemUI component missing!");
            return;
        }

        // Assign references BEFORE activating.
        shopItemUI.item = item;
        shopItemUI.shop = this;

        shopItemTransform.Find("itemImage")
            .GetComponent<Image>().sprite = item.icon;

        shopItemTransform.Find("PurchasedIcon")
            .GetComponent<Image>().enabled = item.isPurchased;

        Button buyButton =
            shopItemTransform.Find("BuyButton").GetComponent<Button>();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => Purchase(item));

        // Activate only after everything is assigned.
        shopItemTransform.gameObject.SetActive(true);
    }


    public void RefreshUIScroll()
    {
        Canvas.ForceUpdateCanvases();
        //fitter.SetLayoutVertical();
        Debug.Log("refreshing ui scroll wheel");
    }

    public void ShowSelectedItemGroup()
    {
        ShowCategory(categoryToDisplay);
        RefreshUIScroll();
    }


    public void ShowHats()
    {
        ShowCategory(Item.ItemType.Hat);
        categoryToDisplay = Item.ItemType.Hat;
        RefreshUIScroll();
    }

    public void ShowShirts()
    {
        ShowCategory(Item.ItemType.Shirt);
        categoryToDisplay = Item.ItemType.Shirt;
        RefreshUIScroll();
    }

    public void ShowPants()
    {
        ShowCategory(Item.ItemType.Pants);
        categoryToDisplay = Item.ItemType.Pants;
        RefreshUIScroll();
    }

    public void ShowShoes()
    {
        ShowCategory(Item.ItemType.Shoes);
        categoryToDisplay = Item.ItemType.Shoes;
        RefreshUIScroll();
    }

    public void ShowAccessories()
    {
        ShowCategory(Item.ItemType.Accessories);
        categoryToDisplay = Item.ItemType.Accessories;
        RefreshUIScroll();
    }

    public void ShowChairs()
    {
        ShowCategory(Item.ItemType.Chair);
        categoryToDisplay = Item.ItemType.Chair;
        RefreshUIScroll();
    }

    public void ShowBeds()
    {
        ShowCategory(Item.ItemType.Beds);
        categoryToDisplay = Item.ItemType.Beds;
        RefreshUIScroll();
    }

    public void ShowTables()
    {
        ShowCategory(Item.ItemType.Table);
        categoryToDisplay = Item.ItemType.Table;
        RefreshUIScroll();
    }

    public void ShowShelves()
    {
        ShowCategory(Item.ItemType.Shelf);
        categoryToDisplay = Item.ItemType.Shelf;
        RefreshUIScroll();
    }

    public void ShowDecorations()
    {
        ShowCategory(Item.ItemType.Decorations);
        categoryToDisplay = Item.ItemType.Decorations;
        RefreshUIScroll();
    }

    public void ShowAppliances()
    {
        ShowCategory(Item.ItemType.Appliances);
        categoryToDisplay = Item.ItemType.Appliances;
        RefreshUIScroll();
    }

    public void ShowLighting()
    {
        ShowCategory(Item.ItemType.Lighting);
        categoryToDisplay = Item.ItemType.Lighting;
        RefreshUIScroll();
    }

    public void ShowPets()
    {
        ShowCategory(Item.ItemType.Pets);
        categoryToDisplay = Item.ItemType.Pets;
        RefreshUIScroll();
    }

    public void ShowWallpaper()
    {
        ShowCategory(Item.ItemType.Wallpaper);
        categoryToDisplay = Item.ItemType.Wallpaper;
        RefreshUIScroll();
    }

    public void ShowFlooring()
    {
        ShowCategory(Item.ItemType.Flooring);
        categoryToDisplay = Item.ItemType.Flooring;
        categoryToDisplay = Item.ItemType.Flooring;
        RefreshUIScroll();
    }

    public void ShowMisc()
    {
        ShowCategory(Item.ItemType.Miscellaneous);
        categoryToDisplay = Item.ItemType.Miscellaneous;
        RefreshUIScroll();
    }
}
