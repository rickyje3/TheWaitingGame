using UnityEngine;
using UnityEngine.EventSystems;


public class Item3DViewer : MonoBehaviour, IDragHandler
{
    //This is probably childed under the raw image

    [SerializeField] private UI_Shop shop;

    private GameObject itemPrefab; // The 3D model of the item to be displayed in the viewer
    private GameObject characterModel; // The 3D model of the character to be displayed in the viewer

    public Transform hatSocket;
    public Transform shirtSocket;
    public Transform pantsSocket;
    public Transform leftEyeSocket;
    public Transform rightEyeSocket;
    public Transform backSocket;
    public Transform leftHandSocket;
    public Transform rightHandSocket;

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

        if(item.isCosmetic)
        {
            characterModel = Instantiate(item.Prefab, new Vector3(1000, 1000, 1000), Quaternion.identity);
            
            if(item.itemType == Item.ItemType.Shirt)
            {
                // put item in shirt socket
            }
            else if (item.itemType == Item.ItemType.Hat)
            {
                // put item in hat socket
            }
            else if (item.itemType == Item.ItemType.Pants)
            {
                // put item in pants socket
            }
            else if (item.itemType == Item.ItemType.Accessories)
            {
                // figure out what socket we need for this
            }

            characterModel.SetActive(true);
            Debug.Log("Fired event: Character selected: " + item.itemName);
            return;
        }

        if (item.isFloorObject || item.isWallObject)
        {
            characterModel.SetActive(false);
            itemPrefab = Instantiate(item.Prefab, new Vector3(1000, 1000, 1000), Quaternion.identity);
            Debug.Log("Fired event: Item selected: " + item.itemName);
        }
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
