using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public class SceneControllerW : Singleton<SceneControllerW>
{
    public GameObject playerPrefab;
    private bool isTransitioning;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
    }

    public void TransitionToDestination(TransitionPoint transitionPoint)
    {
        if (isTransitioning || transitionPoint == null)
            return;

        string sceneName;
        switch (transitionPoint.transitionType)
        {
            case TransitionPoint.TransitionType.SameScene:
                sceneName = SceneManager.GetActiveScene().name;
                break;
            case TransitionPoint.TransitionType.DifferentScene:
                sceneName = transitionPoint.sceneName;
                break;
            default:
                Debug.LogWarning("Unsupported transition type.", this);
                return;
        }

        if (SceneManager.GetActiveScene().name != sceneName)
        {
            // Reject invalid setup before unloading the current scene.
            if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning("Transition scene is not available: " + sceneName, this);
                return;
            }
            if (playerPrefab == null)
            {
                Debug.LogWarning("Transition player prefab is not assigned.", this);
                return;
            }
        }

        isTransitioning = true;
        StartCoroutine(Transition(sceneName, transitionPoint.destinationTag));
    }

    IEnumerator Transition(string sceneName, TransitionDestination.DestinationTag destinationTag)
    {
        try
        {
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                yield return SceneManager.LoadSceneAsync(sceneName);
                var destination = GetDestination(destinationTag);
                if (destination == null)
                {
                    Debug.LogWarning("No transition destination in scene " + sceneName + ": " + destinationTag, this);
                    yield break;
                }

                Instantiate(playerPrefab, destination.transform.position, destination.transform.rotation);
            }
            else
            {
                var destination = GetDestination(destinationTag);
                if (destination == null)
                {
                    Debug.LogWarning("No transition destination in scene " + sceneName + ": " + destinationTag, this);
                    yield break;
                }

                var manager = GameManager.Instance;
                if (manager == null || manager.playerStats == null)
                {
                    Debug.LogWarning("No player is registered for the transition.", this);
                    yield break;
                }

                var player = manager.playerStats.gameObject;
                var playerAgent = player.GetComponent<NavMeshAgent>();
                var agentWasEnabled = playerAgent != null && playerAgent.enabled;
                if (agentWasEnabled)
                    playerAgent.enabled = false;

                player.transform.SetPositionAndRotation(destination.transform.position, destination.transform.rotation);

                if (agentWasEnabled)
                    playerAgent.enabled = true;
            }

            yield return null;
        }
        finally
        {
            // Also release the guard if a configuration check exits early.
            isTransitioning = false;
        }
    }

    private TransitionDestination GetDestination(TransitionDestination.DestinationTag destinationTag)
    {
        var entrances = FindObjectsOfType<TransitionDestination>();

        for (int i = 0; i < entrances.Length; i++)
        {
            if (entrances[i].destinationTag == destinationTag)
                return entrances[i];
        }

        return null;
    }
}
