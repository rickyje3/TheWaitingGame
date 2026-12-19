using Unity.AI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using static DesktopActivityManager;

public class Player : MonoBehaviour
{
    [System.Serializable]
    public class ActivityData
    {
        public ActivityType activity;
        public Transform targetLocation;
        public string animationName;
    }

    public DesktopActivityManager activityManager;

    public NavMeshAgent agent;
    //public Animator animator;

    private Camera mainCamera;

    public ActivityData[] activities;

    private ActivityType currentActivity;

    private Vector3 mouseOffset;
    public float dragDepth;

    [SerializeField] private float sampleDistance = 3f;

    private bool isDragging;

    public Transform respawnPos;


    void Start()
    {
        if(activityManager == null)
        FindAnyObjectByType<DesktopActivityManager>();

        if(agent == null)
        agent = GetComponent<NavMeshAgent>();

        mainCamera = Camera.main;
    }

    void Update()
    {
        // Only react when the enum changes
        if (currentActivity != activityManager.CurrentActivity)
        {
            currentActivity = activityManager.CurrentActivity;
            Debug.Log("Applying activity: " + currentActivity);
            ApplyActivity(currentActivity);
        }

        if (!isDragging)
            return;

        // Continue holding the object while mouse is pressed.
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition =
                Input.mousePosition + mouseOffset;

            mousePosition.z = dragDepth;

            transform.position =
                mainCamera.ScreenToWorldPoint(mousePosition);
        }
        else
        {
            DropObject();
        }
    }

    void ApplyActivity(ActivityType activity)
    {
        foreach (ActivityData data in activities)
        {
            if (data.activity == activity)
            {
                Debug.Log("Player activity changed to: " + activity);
                // Move character
                if (data.targetLocation != null)
                {
                    agent.SetDestination(data.targetLocation.position);
                }

                // Play animation
                //animator.CrossFade(data.animationName, 0.2f);

                break;
            }
        }
    }

    private Vector3 GetMousePos()
    {
        return Camera.main.WorldToScreenPoint(transform.position);  
    }

    private void OnMouseDown()
    {
        isDragging = true;

        // Remember the object's position relative to the mouse
        mouseOffset = GetMousePos() - Input.mousePosition;

        // Preserve its distance from the camera while dragging
        dragDepth = GetMousePos().z;

        // Disable navigation so the object can leave
        agent.enabled = false;
    }

    private void DropObject()
    {
        isDragging = false;

        if (NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
        {
            transform.position = hit.position;
            agent.enabled = true;
        }
        else
        {
            Debug.LogWarning("No NavMesh found near drop position.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lava"))
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        this.gameObject.transform.position = respawnPos.position;
    }
}

