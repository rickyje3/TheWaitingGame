using System;
using Alchemy.Inspector;
using UnityEngine;
using Utilities.SaveLoad;

namespace Tasks.TaskUI
{
    public class TaskList : MonoBehaviour
    {
        /// <summary>
        /// The prefab for the TaskListItem UI element that will be instantiated for each task in the list.
        /// </summary>
        [SerializeField] private TaskListItem taskListItemPrefab;

        /// <summary>
        /// The transform under which the TaskListItem UI elements will be instantiated.
        /// This is typically a UI container such as a Vertical Layout Group or a Scroll View content
        /// </summary>
        [SerializeField] private Transform taskListContainer;

        /// <summary>
        /// The data storage that holds the task data to be displayed in the list.
        /// This is NOT an optional field, as the TaskList requires a valid data storage to function correctly.
        /// </summary>
        [SerializeReference] private IStorage<TaskData> taskDataStorage;

        /// <summary>
        /// The CreateTaskScreen component that will be used to create new tasks.
        /// This is NOT an optional field, as the TaskList requires a valid CreateTaskScreen to function correctly.
        /// </summary>
        [SerializeField] private CreateTaskScreen createTaskScreen;

        /// <summary>
        /// A reference to the TaskDataManager that manages the task data for this list.
        /// </summary>
        [SerializeField] private TaskDataManager taskDataManager;

        private void OnEnable()
        {
            PopulateTaskList();
        }

        private void Start()
        {
            PopulateTaskList();
        }

        /// <summary>
        /// A function to populate the task list UI with TaskListItem elements based on the stored task data.
        /// </summary>
        [Button, DisableInEditMode]
        private void PopulateTaskList()
        {
            // Clear any existing TaskListItem UI elements in the container.
            ClearTaskList();

            // Get all the unique IDs of the stored task data items.
            var taskIDs = taskDataStorage.GetAllStoredItemIDs();

            // Iterate through each unique ID and create a TaskListItem for each corresponding TaskData.
            foreach (var taskID in taskIDs)
            {
                var optionalTaskData = taskDataStorage.LoadItem(taskID);

                // Only create a TaskListItem if the TaskData exists (i.e., HasValue is true).
                if (!optionalTaskData.Unwrap(out var taskData))
                    continue;

                // Instantiate a new TaskListItem UI element from the prefab.
                var taskListItem = Instantiate(taskListItemPrefab, taskListContainer);

                // Set the TaskData for the newly created TaskListItem.
                taskListItem.SetTaskData(taskDataManager, taskDataStorage, taskData);
            }
        }

        private void ClearTaskList()
        {
            // Get all the TaskListItem components that are children of the taskListContainer.
            var children = taskListContainer.GetComponentsInChildren<TaskListItem>();

            // Destroy all existing TaskListItem UI elements in the container.
            foreach (var child in children)
                Destroy(child.gameObject);
        }

        public void OpenTaskCreationScreen()
        {
            // Close this game object
            gameObject.SetActive(false);

            // Open the task creation screen and pass in the current TaskDataStorage for saving new tasks.
            createTaskScreen.OpenCreateTaskScreen(gameObject, taskDataStorage);
        }

        public void BackButtonClicked()
        {
            // Close the task creation screen and return to the previous screen.
            gameObject.SetActive(false);
        }
    }
}