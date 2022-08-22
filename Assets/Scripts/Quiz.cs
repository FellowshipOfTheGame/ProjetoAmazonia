using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Quiz : MonoBehaviour
{
    [SerializeField] private TMP_Text perguntaText;
    [SerializeField] private TMP_Text playerTurnText;
    [SerializeField] private Button[] botoes;
    [SerializeField] private Image[] imagens;
    [SerializeField] private Sprite spriteCorreto;
    [SerializeField] private Sprite spriteErrado;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject onca;
    
    public bool isVF;
    private bool _useShortcut;
    public ListaDePerguntas listaDePerguntas;
    
    private TMP_Text[] _textoBotoes;
    
    private Dado _dado;
    private GameManager _gameManager;
    private MinigameManager _minigameManager;
    private Resultados _resultados;

    private int _player;
    private int _numeroDeCasasAndar;
    private int _perguntaAleatoria;
    private int _indiceRespostaCorreta;
    private int _indiceRespostaRespondida;
    private bool _isCorrect;

    [SerializeField] private AudioClip somRespostaCorreta;
    [SerializeField] private AudioClip somRespostaErrada;
    [SerializeField] private AudioClip somPedagioOnca;
    [SerializeField] private float volumeSomResposta = 1.0f;
    [SerializeField] private float volumePedagioOnca = 1.0f;

    private void Awake()
    {
        _textoBotoes = new TMP_Text[botoes.Length];
        
        _resultados = FindObjectOfType<Resultados>(true);
        _minigameManager = FindObjectOfType<MinigameManager>(true);
        _dado = FindObjectOfType<Dado>();
        _gameManager = FindObjectOfType<GameManager>();
        
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });

        for (int i = 0; i < botoes.Length; i++)
        {
            if (isVF)
            {
                _textoBotoes[i] = botoes[i].GetComponentInChildren<TMP_Text>();   
            }
            else
            {
                _textoBotoes[i] = botoes[i].transform.parent.GetComponentInChildren<TMP_Text>();
            }
        }
    }

    private void OnEnable()
    {
        foreach (Button button in botoes)
        {
            button.interactable = true;
        }
        
        if (onca != null)
            onca.SetActive(true);

        _numeroDeCasasAndar = 0;
        _useShortcut = false;

        _perguntaAleatoria = Random.Range(0, isVF ? listaDePerguntas.perguntasVF.Count : listaDePerguntas.perguntasAlternativas.Count);

        _player = _dado ? _dado.jogador : 0;
        
        playerTurnText.text = $"Vez do jogador {(_player + 1).ToString()}";

        perguntaText.text = isVF ? listaDePerguntas.perguntasVF[_perguntaAleatoria].pergunta : listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].pergunta;


        if (isVF)
        {
            for (int i = 0; i < botoes.Length; i++)
            {
                int index = i;
                if (i == 0)
                {
                    _textoBotoes[i].text = "Verdadeiro";

                    if (listaDePerguntas.perguntasVF[_perguntaAleatoria].respostaCorreta)
                    {
                        botoes[i].onClick.AddListener(delegate { RespostaCorreta(index); });
                        _indiceRespostaCorreta = i;
                    }

                    else
                        botoes[i].onClick.AddListener(delegate { RespostaErrada(index); });
                }
                else if (i == 1)
                {
                    _textoBotoes[i].text = "Falso";

                    if (listaDePerguntas.perguntasVF[_perguntaAleatoria].respostaCorreta)
                        botoes[i].onClick.AddListener(delegate { RespostaErrada(index); });

                    else
                    {
                        botoes[i].onClick.AddListener(delegate { RespostaCorreta(index); });
                        _indiceRespostaCorreta = i;
                    }
                }
                else
                {
                    botoes[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            AudioManager.Instance?.PlaySoundEffect(somPedagioOnca, volumePedagioOnca);
            
            for (int i = 0; i < botoes.Length; i++)
            {
                if (i <= listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].respostas.Length)
                {
                    int index = i;
                    _textoBotoes[i].text = listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].respostas[i];

                    if (i == listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].respostaCorreta)
                    {
                        botoes[i].onClick.AddListener(delegate { RespostaCorreta(index); });
                        _indiceRespostaCorreta = i;
                    }
                    else
                    {
                        botoes[i].onClick.AddListener(delegate { RespostaErrada(index); });
                    }
                }
                else
                {
                    botoes[i].gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnDisable()
    {
        if (_gameManager)
        {
            _gameManager.BonusMinigame(_player, _numeroDeCasasAndar, _useShortcut);
        }

        foreach (Button button in botoes)
        {
            button.onClick.RemoveAllListeners();
            button.gameObject.SetActive(true);
        }
        
        continueButton.gameObject.SetActive(false);
        AllImagesAlphaZero();
    }

    
    private void RespostaCorreta(int buttonIndex)
    {
        _isCorrect = true;
        _indiceRespostaRespondida = buttonIndex;
        print("Resposta Correta");
        _numeroDeCasasAndar = Random.Range(1, 3);
        AudioManager.Instance?.PlaySoundEffect(somRespostaCorreta, volumeSomResposta);

        foreach (var button in botoes)
        {
            button.interactable = false;
        }

        StartCoroutine(ShowAnswer());
    }

    private void RespostaErrada(int buttonIndex)
    {
        _isCorrect = false;
        _indiceRespostaRespondida = buttonIndex;
        Debug.Log("Resposta Errada");
        AudioManager.Instance?.PlaySoundEffect(somRespostaErrada, volumeSomResposta);
        
        foreach (var button in botoes)
        {
            button.interactable = false;
        }
        
        StartCoroutine(ShowAnswer());
    }
    
    public void ShowResults()
    {
        _resultados.gameObject.SetActive(true);
        if (onca != null)
            onca.SetActive(false);
        
        if (_isCorrect)
        {
            switch (_minigameManager.estadoMinigame)
            {
                case EstadoMinigame.PedagioOnca:
                    _useShortcut = true;
                    _resultados.SetText($"O jogador {(_player + 1).ToString()} acertou e anda " +
                                        $"{_numeroDeCasasAndar.ToString()} casas pelo atalho!");
                    _resultados.SetImage(listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].image);
                    break;
                case EstadoMinigame.ParadaObrigatoria:
                    _resultados.SetText($"Todos acertaram e andam " +
                                        $"{_numeroDeCasasAndar.ToString()} casas");
                    break;
                default:
                    _resultados.SetText($"O jogador {(_player + 1).ToString()} acertou e anda " +
                                        $"{_numeroDeCasasAndar.ToString()} casas");
                    _resultados.SetImage(listaDePerguntas.perguntasVF[_perguntaAleatoria].image);
                    break;
            }
        }
        else
        {
            if (_minigameManager.estadoMinigame == EstadoMinigame.ParadaObrigatoria)
            {
                _resultados.SetText($"Todos erraram");
            }   
            else
            {
                _resultados.SetText($"O jogador {(_player + 1).ToString()} errou");

                if (_minigameManager.estadoMinigame == EstadoMinigame.PedagioOnca)
                    _resultados.SetImage(listaDePerguntas.perguntasAlternativas[_perguntaAleatoria].image);
                else
                    _resultados.SetImage(listaDePerguntas.perguntasVF[_perguntaAleatoria].image);

            }
        }
    }

    private IEnumerator ShowAnswer()
    {
        if (_indiceRespostaCorreta == _indiceRespostaRespondida)
        {
            imagens[_indiceRespostaRespondida].color = new Color(1f, 1f, 1f, 1f);
            imagens[_indiceRespostaRespondida].sprite = spriteCorreto;
        }
        else
        {
            imagens[_indiceRespostaRespondida].color = new Color(1f, 1f, 1f, 1f);
            imagens[_indiceRespostaRespondida].sprite = spriteErrado;
            yield return new WaitForSeconds(1f);
            imagens[_indiceRespostaCorreta].color = new Color(1f, 1f, 1f, 1f);
            imagens[_indiceRespostaCorreta].sprite = spriteCorreto;
        }
        
        continueButton.gameObject.SetActive(true);
        
        yield return null;
    }
    
    private void AllImagesAlphaZero()
    {
        foreach (Image image in imagens)
        {
            image.color = new Color(1f, 1f, 1f, 0f);
        }
    }
}