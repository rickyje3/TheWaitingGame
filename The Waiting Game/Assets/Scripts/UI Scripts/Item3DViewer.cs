using UnityEngine;
using UnityEngine.EventSystems;


public class Item3DViewer : MonoBehaviour, IDragHandler
{
    [SerializeField] private UI_Shop shop;

    private GameObject itemPrefab;

    [SerializeField] private float rotationSpeed = 0.8f;
    [SerializeField] private float minXRotation = -80f;
    [SerializeField] private float maxXRotation = 80f;

    private float rotationX;
    private float rotationY;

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

    public void OnDrag(PointerEventData eventData)
    {
        rotationX -= -eventData.delta.y * rotationSpeed;
        rotationY -= eventData.delta.x * rotationSpeed;

        //Prevent flipping upside down.
        rotationX = Mathf.Clamp(rotationX, minXRotation, maxXRotation);

        itemPrefab.transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }
}
