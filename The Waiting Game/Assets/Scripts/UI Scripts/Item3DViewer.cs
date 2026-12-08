using UnityEngine;

public class Item3DViewer : MonoBehaviour
{
    [SerializeField] private UI_Shop shop;

    private GameObject itemPrefab;

    private void Start()
    {
        shop.OnItemSelected += OnItemSelected; 
    }

    private void OnItemSelected(object sender, Item item)
    {
        if (itemPrefab != null)
        {
            DestroyImmediate(itemPrefab, true);
        }

        itemPrefab = Instantiate(item.Prefab, new Vector3(1000, 1000, 1000), Quaternion.identity);
        Debug.Log("Fired event: Item selected: " + item.itemName);
    }
}
