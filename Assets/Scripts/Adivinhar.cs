using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Adivinhar : MonoBehaviour
{
    [SerializeField] AdivinhacaoMinigame adivinhacaoMinigame;
    [SerializeField] private Image animalPlantaImage;
    [SerializeField] private TMP_Text playerTurnText;
    [SerializeField] private TMP_Text minigameTitleText;
    
    private Button[] _buttons;
    private TMP_Text[] _textButtons;
    
    private RectTransform _animalPlantaRectTransform;
    private Resultados _resultados;
    private Dado _dado;
    private GameManager _gameManager;
    
    private int[] _ordemJogada;
    
    private int _randomNumber;
    private int _player;
    private int _numeroDeCasasAndar;

    [SerializeField] private AudioClip somRespostaCorreta;
    [SerializeField] private AudioClip somRespostaErrada;
    [SerializeField] private float volumeSomResposta = 1.0f;


    private void Awake()
    {
        _animalPlantaRectTransform = animalPlantaImage.GetComponent<RectTransform>();
        _buttons = GetComponentsInChildren<Button>();
        _resultados = FindObjectOfType<Resultados>(true);
        _dado = FindObjectOfType<Dado>(true);
        _gameManager = FindObjectOfType<GameManager>();
        
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });
        
        _textButtons = new TMP_Text[_buttons.Length];

        // ?: Instantiate buttons according to the number of alternatives
        for (int i = 0; i < _buttons.Length; i++)
        {
            _textButtons[i] = _buttons[i].GetComponentInChildren<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        _numeroDeCasasAndar = 0;

        _animalPlantaRectTransform.sizeDelta *= 128;

        adivinhacaoMinigame.GenerateGame();
        animalPlantaImage.sprite = adivinhacaoMinigame.question.photo;
        minigameTitleText.text = $"Qual é o {(adivinhacaoMinigame.usingAnimals ? "animal" : "planta")}?";

        _player = _dado ? _dado.jogador : 0;
        playerTurnText.text = $"Vez do jogador {(_player + 1).ToString()}";

        if (_ordemJogada == null)
        {
            int playersCount;
            
            try
            {
                playersCount = PlayersData.instance.players.Count;
            }
            catch (NullReferenceException)
            {
                playersCount = 1;
            }
            
            _ordemJogada = new int[playersCount];
        
            for (int i = 0; i < playersCount; i++)
            {
                _ordemJogada[i] = i;
            }
        }
        
        FisherYatesShuffle(_ordemJogada);

        for (int i = 0; i < _buttons.Length; i++)
        {
            _textButtons[i].text = adivinhacaoMinigame.alternatives[i].name;

            if (i == adivinhacaoMinigame.answerIndex)
            {
                _buttons[i].onClick.AddListener(RespostaCorreta);
            }
            else
            {
                var i1 = i;
                _buttons[i].onClick.AddListener(delegate { RespostaErrada(_buttons[i1]); });
            }
        }
    }

    private void OnDisable()
    {
        if (_gameManager)
        {
            _gameManager.BonusMinigame(_player, _numeroDeCasasAndar);
        }

        foreach (var button in _buttons)
        {
            button.onClick.RemoveAllListeners();
            button.interactable = true;
        }
    }

    // TODO: Add living being name to results text
    private void RespostaCorreta()
    {
        print($"O jogador {_player.ToString()} acertou");
        _resultados.gameObject.SetActive(true);
        _numeroDeCasasAndar = Random.Range(1, 3);
        _resultados.SetText($"O jogador {(_player + 1).ToString()} acertou e anda " +
                                          $"{_numeroDeCasasAndar.ToString()} {(_numeroDeCasasAndar == 1 ? "casa" : "casas")}", true);
        _resultados.SetImage(adivinhacaoMinigame.question.photo);
        AudioManager.Instance?.PlaySoundEffect(somRespostaCorreta, volumeSomResposta);
    }

    // TODO: Add correct answer living being name and photo so that the player can learn  
    private void RespostaErrada(Button button)
    {
        button.interactable = false;
        Debug.Log("Resposta errada");
        _animalPlantaRectTransform.sizeDelta /= 2;
        
        for (int i = 0; i < _ordemJogada.Length; i++)
        {
            if (_ordemJogada[i] != _player) continue;
            _player = _ordemJogada[(i + 1) % _ordemJogada.Length];
            break;
        }
        
        playerTurnText.text = $"Vez do jogador {(_player + 1).ToString()}";
        AudioManager.Instance?.PlaySoundEffect(somRespostaErrada, volumeSomResposta);
    }

    private void FisherYatesShuffle(int[] array)
    {
        int tamanho = array.Length;

        for (int i = 0; i < tamanho - 1; i++)
        {
            int r = i + Random.Range(0, tamanho - i);

            (array[r], array[i]) = (array[i], array[r]);
        }
    }
}
