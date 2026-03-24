using UnityEngine;

public class MazeExit : MonoBehaviour
{
    public bool isUnlocked = false;
    public GameObject lockedVisual;
    public GameObject unlockedVisual;

    void Start()
    {
        RefreshVisuals();
    }

    public void UnlockExit()
    {
        isUnlocked = true;
        RefreshVisuals();
    }

    public void ResetExit()
    {
        isUnlocked = false;
        RefreshVisuals();
    }

    void RefreshVisuals()
    {
        if (lockedVisual != null)
            lockedVisual.SetActive(!isUnlocked);

        if (unlockedVisual != null)
            unlockedVisual.SetActive(isUnlocked);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isUnlocked) return;
        if (!other.CompareTag("Player")) return;

        if (Level3MazeController.Instance != null)
        {
            Level3MazeController.Instance.CompleteMaze();
        }
    }
}