using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridInputManager : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;

    private Vector3 lastPosition;

    [SerializeField] private LayerMask placementLayermask;
    [SerializeField] private LayerMask hoverableLayermask;

    public event Action OnClicked, OnExit;

    public MainMenu mainMenu;
    public Image mainMenuImage;
    public LayoutGroup layoutGroup;

    public GameObject upgradesMenu;

    public GameObject dailiesMenu;

    public GameObject uiRoot;

    public DragAcrossScreen dragAcrossScreen;
    public ScaleSize scaleSize;


    private void Update()
    { 
        //If you're adding to this bs again make sure to check desktop activity manager to add new menu to if statement for using escape to close
        if (Input.GetMouseButtonDown(0))
        {
            OnClicked?.Invoke();
            //Debug.Log("Mouse Click from " + GetEntityId());
        }
        if (Input.GetKeyDown(KeyCode.Escape) && mainMenu.isShopOpen)
        {
            OnExit?.Invoke(); // Invoke the OnExit event to notify subscribers that the shop menu is being closed
            mainMenu.ShopIsClosed();
            mainMenuImage.enabled = true;
            layoutGroup.gameObject.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.Escape) && mainMenu.isUpgradesOpen)
        {
            OnExit?.Invoke();
            mainMenu.UpgradesIsClosed();
            mainMenu.CloseMenu();
            upgradesMenu.SetActive(false);
            mainMenuImage.enabled = true;
            layoutGroup.gameObject.SetActive(true);
 
            Debug.Log("Closing Upgrades Menu");
        }
        if (Input.GetKeyDown(KeyCode.Escape) && mainMenu.isDailiesOpen)
        {
            OnExit?.Invoke();
            dailiesMenu.SetActive(false);
            mainMenuImage.enabled = true;
            layoutGroup.gameObject.SetActive(true);
            mainMenu.DailiesIsClosed();
            mainMenu.CloseMenu();

            Debug.Log("Closing Dailies Menu");
        }
        if (Input.GetKeyDown(KeyCode.F12))
        {
            mainMenu.RecenterGame();
            Debug.Log("Recentering");
        }


        // =========================================================
        // RAYCAST DETECTION
        // =========================================================

        Vector3 mousePos =
            Input.mousePosition;

        Ray ray =
            sceneCamera.ScreenPointToRay(mousePos);

        RaycastHit hit;


        bool hitHoverable =
            Physics.Raycast(
                ray,
                out hit,
                Mathf.Infinity,
                hoverableLayermask
            );


        // =========================================================
        // UI VISIBILITY
        // =========================================================

        if (hitHoverable &&
            !mainMenu.isShopOpen ||
            dragAcrossScreen.isMoveDragging ||
            scaleSize.isScaleDragging)
        {
            scaleSize.gameObject.SetActive(true);
            dragAcrossScreen.gameObject.SetActive(true);
        }
        else
        {
            scaleSize.gameObject.SetActive(false);
            dragAcrossScreen.gameObject.SetActive(false);
        }
    }

    public bool IsPointerOverUI()
        => EventSystem.current.IsPointerOverGameObject();

    public Vector3 GetSelectedMousePosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = sceneCamera.nearClipPlane;
        Ray ray = sceneCamera.ScreenPointToRay(mousePos);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * 1000f, Color.red);

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, placementLayermask))
        {
            lastPosition = hit.point;
        }

        //Debug.Log("MISS");

        return lastPosition;
    }
}
