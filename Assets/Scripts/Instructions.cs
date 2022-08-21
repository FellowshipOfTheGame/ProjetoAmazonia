using UnityEngine;

public class Instructions : MonoBehaviour
{
    public void StartButton()
    {
        gameObject.SetActive(false);
        FindObjectOfType<MinigameManager>().StartCurrentMinigame();
    }
}
