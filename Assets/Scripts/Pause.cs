using UnityEngine;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject optionsCanvas;
    
    private SceneTransition _sceneTransition;
    private AnimalAnimation[] _animalAnimations;
    private PlayersData _playersData;

    private void Awake()
    {
        _playersData = FindObjectOfType<PlayersData>();
        _sceneTransition = SceneTransition.instance;
        _animalAnimations = FindObjectsOfType<AnimalAnimation>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseOrResumeGame();
        }
    }
    
    // TODO: Colocar um botao no tabuleiro para pausar o jogo
    public void PauseOrResumeGame()
    {
        pauseCanvas.SetActive(!pauseCanvas.activeSelf);

        if (pauseCanvas.activeSelf)
        {
            foreach (var animal in _animalAnimations)
            {
                animal.gameObject.SetActive(false);
            }
        }
        else
        {
            foreach (var animal in _animalAnimations)
            {
                animal.gameObject.SetActive(true);
            }
        }
        
        Time.timeScale = pauseCanvas.activeSelf ? 0f : 1f;
    }

    public void BackButton()
    {
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
        
        foreach (var animal in _animalAnimations)
        {
            animal.gameObject.SetActive(true);
        }
    }

    public void MenuButton()
    {
        Time.timeScale = 1f;
        _playersData.ErasePlayers();
        _sceneTransition.LoadScene("Menu");
    }

    public void OptionsButton()
    {
        pauseCanvas.SetActive(false);
        optionsCanvas.SetActive(true);
    }
}
