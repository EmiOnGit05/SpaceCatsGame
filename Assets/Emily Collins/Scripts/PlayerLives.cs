using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLives : MonoBehaviour
{
    public int maxLives = 3;
    private int currentLives;

    public List<GameObject> lifeIcons;
    private PlayerController playerController;

    void Start()
    {
        currentLives = maxLives;
        playerController = GetComponent<PlayerController>();
        UpdateLivesDisplay();
    }

    public void LoseLife()
    {
        currentLives--;
        UpdateLivesDisplay();

        if (currentLives > 0)
        {
            Invoke(nameof(RespawnPlayer), 1f);
        }
        else
        {
            return;
        }
    }

    private void UpdateLivesDisplay()
    {
        for (int i = 0; i < lifeIcons.Count; i++)
        {
            lifeIcons[i].SetActive(i < currentLives);
        }
    }

    private void RespawnPlayer()
    {
        playerController.gameObject.SetActive(true);
        playerController.transform.position = new Vector3(0, -3.5f, 0);
    }

}
