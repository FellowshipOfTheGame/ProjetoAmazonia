using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SorteReves : MonoBehaviour
{
    [SerializeField] SorteOuRevesContent sorteRevesContent;
    
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text sorteRevesNeutroText;
    [SerializeField] private TMP_Text eventText;
    private SorteRevesScriptableObject selectedSorteReves;
    [SerializeField] private AudioClip somSorte;
    [SerializeField] private AudioClip somReves;
    [SerializeField] private float volumeSom = 1.0f;
    [SerializeField] private Image image;

    private Dado _dado;
    private GameManager _gameManager;
    
    private int _player;
    private int _numeroDeCasasAndar;

    private void Awake()
    {
        _dado = FindObjectOfType<Dado>(true);
        _gameManager = FindObjectOfType<GameManager>();
    }

    private void OnEnable()
    {
        selectedSorteReves = sorteRevesContent.GetRandomSorteReves();

        _player = _dado ? _dado.jogador : 0;
        _numeroDeCasasAndar = selectedSorteReves.casasAndadas;

        sorteRevesNeutroText.SetText(selectedSorteReves.GetEventTypeText());
        eventText.SetText(selectedSorteReves.texto);
        resultText.SetText(selectedSorteReves.GetResult());
        image.sprite = selectedSorteReves.sprite;
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(_numeroDeCasasAndar > 0 ? somSorte : somReves, volumeSom);
    }
    
    private void OnDisable()
    {
        if (_gameManager)
        {
            _gameManager.BonusMinigame(_player, _numeroDeCasasAndar);
        }
    }

    public void BotaoVoltarClick()
    {
        //players.AndarCasas(sorteRevesScriptableObjects[numSorteado].casasAndadas);
        gameObject.SetActive(false);
    }
}
