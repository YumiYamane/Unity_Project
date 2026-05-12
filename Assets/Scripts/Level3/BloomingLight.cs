using System.Collections.Generic;
using UnityEngine;

public class BloomingLight : MonoBehaviour
{
    public bool isHit = true;
    public int hitPoints = 3;
    public int missPointLoss = 2;
    public float missDamage = 1f;

    public GameObject hitEffect;
    public GameObject missEffect;

    private bool alreadyUsed = false;
    
    public static List<BloomingLight> All = new List<BloomingLight>();

    void Awake()
    {
        All.Add(this);
    }
    
    void OnDestroy()
    {
        All.Remove(this);
    }

    public void Dig()
    {
        if (alreadyUsed) return;
        alreadyUsed = true;

        if (isHit)
        {
            if (Level3MazeController.Instance != null)
                Level3MazeController.Instance.RegisterCorrectDig(hitPoints);

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
        else
        {
            if (Level3MazeController.Instance != null)
                Level3MazeController.Instance.RegisterWrongDig(missPointLoss, missDamage);

            if (missEffect != null)
                Instantiate(missEffect, transform.position, Quaternion.identity);
        }
    }

    public void ResetLight()
    {
        alreadyUsed = false;
        gameObject.SetActive(true);
        GetComponent<PickUp>()?.ResetPickUp();
    }
}