using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

public class ParadaObrigatoria : MonoBehaviour
{
    [SerializeField] private MandatoryStops mandatoryStops;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text topicText;
    [SerializeField] private Button answerQuizButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button[] buttons;
    [SerializeField] private Image[] answerResultsIcons;
    [SerializeField] private Sprite correctSprite;
    [SerializeField] private Sprite wrongSprite;
    [SerializeField] private GameObject videoCanvas;
    [SerializeField] private GameObject quizCanvas;
    [SerializeField] private AudioClip somParadaObrigatoria;
    [SerializeField] private AudioClip somRespostaCorreta;
    [SerializeField] private AudioClip somRespostaErrada;
    [SerializeField] private float volumeParadaObrigatoria = 1.0f;
    [SerializeField] private float volumeSomResposta = 1.0f;
    
    private MandatoryStopTopic _mandatoryStopTopic;

    private VideoPlayer _videoPlayer;
    private Dado _dado;
    private int _player;
    private int _numeroDeCasasAndar;
    private int _randomQuestion;
    private int _correctAnswerIndex;
    private int _wrongAnswerIndex;
    private bool _isVideoFinished;
    private bool _useShortcut;
    private bool _isCorrect;
    private GameManager _gameManager;
    private Resultados _resultados;
    private TMP_Text[] _textButtons;

    private void Awake()
    {
        _gameManager = FindObjectOfType<GameManager>();
        _resultados = FindObjectOfType<Resultados>(true);
        _videoPlayer = GetComponentInChildren<VideoPlayer>();
        _dado = FindObjectOfType<Dado>();
        answerQuizButton.onClick.AddListener(AnswerQuizButtonClick);
        AwakeQuiz();
    }
    
    private void OnEnable()
    {
        _mandatoryStopTopic = mandatoryStops.GetRandomTopic();
        topicText.SetText(_mandatoryStopTopic.title);
        continueButton.onClick.AddListener(ShowResults);


        _player = _dado? _dado.jogador : 1;
        AudioManager.Instance?.PlaySoundEffect(somParadaObrigatoria, volumeParadaObrigatoria);
        _videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, _mandatoryStopTopic.videoName);
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        _videoPlayer.EnableAudioTrack(0, true);
        _videoPlayer.Prepare();
        _videoPlayer.Play();
        AudioManager.Instance.IsPlayingVideo = true;
    }

    private void OnDisable()
    {
        _videoPlayer.frame = 0;
        _isVideoFinished = false;
        videoCanvas.SetActive(true);
        quizCanvas.SetActive(false);
        
        if (_gameManager)
        {
            for (int playerId = 0; playerId <_gameManager.qtdPlayers; playerId++)
                _gameManager.BonusMinigame(playerId, _numeroDeCasasAndar, _useShortcut);
        }

        foreach (Button button in buttons)
        {
            button.onClick.RemoveAllListeners();
            button.gameObject.SetActive(true);
        }
        
        continueButton.gameObject.SetActive(false);
        AllImagesAlphaZero();
    }

    private void OnDestroy()
    {
        answerQuizButton.onClick.RemoveAllListeners();
    }

    private void Update()
    {
        if ((ulong) _videoPlayer.frame == _videoPlayer.frameCount - 1 && !_isVideoFinished) // o video acabou
        {
            _isVideoFinished = true;
             AudioManager.Instance.IsPlayingVideo = false;
            answerQuizButton.gameObject.SetActive(true);
        }
    }

    private void AnswerQuizButtonClick()
    {
        videoCanvas.SetActive(false);
        quizCanvas.SetActive(true);
        EnableQuiz();
    }

    private void AwakeQuiz()
    {
        _textButtons = new TMP_Text[buttons.Length];
        
        _resultados = FindObjectOfType<Resultados>(true);
        _dado = FindObjectOfType<Dado>();
        _gameManager = FindObjectOfType<GameManager>();
        
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });

        for (int i = 0; i < buttons.Length; i++)
        {
            _textButtons[i] = buttons[i].transform.parent.GetComponentInChildren<TMP_Text>();
        }
    }
    
    private void EnableQuiz()
    {
        _randomQuestion = Random.Range(0, _mandatoryStopTopic.questions.Count);
        questionText.text = _mandatoryStopTopic.questions[_randomQuestion].pergunta;
        
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            
            _textButtons[i].text = _mandatoryStopTopic.questions[_randomQuestion].respostas[i];

            if (i == _mandatoryStopTopic.questions[_randomQuestion].respostaCorreta)
            {
                buttons[i].onClick.AddListener(delegate { CorrectAnswer(index); });
                _correctAnswerIndex = i;
            }
            else
            {
                buttons[i].onClick.AddListener(delegate { WrongAnswer(index); });
            }
        }
    }
    
    private void CorrectAnswer(int buttonIndex)
    {
        _isCorrect = true;
        _wrongAnswerIndex = buttonIndex;
        print("Resposta Correta");
        _numeroDeCasasAndar = Random.Range(1, 3);
        AudioManager.Instance?.PlaySoundEffect(somRespostaCorreta, volumeSomResposta);

        foreach (var button in buttons)
        {
            button.interactable = false;
        }

        StartCoroutine(ShowAnswer());
    }

    private void WrongAnswer(int buttonIndex)
    {
        _isCorrect = false;
        _wrongAnswerIndex = buttonIndex;
        Debug.Log("Resposta Errada");
        AudioManager.Instance?.PlaySoundEffect(somRespostaErrada, volumeSomResposta);
        
        foreach (var button in buttons)
        {
            button.interactable = false;
        }
        
        StartCoroutine(ShowAnswer());
    }

    private void ShowResults()
    {
        _resultados.gameObject.SetActive(true);
        _resultados.SetImage(_mandatoryStopTopic.image);

        if (_isCorrect)
        {
            _resultados.SetText($"Parabéns, vocês acertaram!! Todos andam {_numeroDeCasasAndar.ToString()} casas.");
        }
        else
        {
            _resultados.SetText("Que pena, vocês não acertaram! Mais sorte da próxima vez.");
        }
    }

    private IEnumerator ShowAnswer()
    {
        if (_correctAnswerIndex == _wrongAnswerIndex)
        {
            answerResultsIcons[_wrongAnswerIndex].color = new Color(1f, 1f, 1f, 1f);
            answerResultsIcons[_wrongAnswerIndex].sprite = correctSprite;
        }
        else
        {
            answerResultsIcons[_wrongAnswerIndex].color = new Color(1f, 1f, 1f, 1f);
            answerResultsIcons[_wrongAnswerIndex].sprite = wrongSprite;
            yield return new WaitForSeconds(1f);
            answerResultsIcons[_correctAnswerIndex].color = new Color(1f, 1f, 1f, 1f);
            answerResultsIcons[_correctAnswerIndex].sprite = correctSprite;
        }
        
        continueButton.gameObject.SetActive(true);
        
        yield return null;
    }
    
    private void AllImagesAlphaZero()
    {
        foreach (Image image in answerResultsIcons)
        {
            image.color = new Color(1f, 1f, 1f, 0f);
        }
    }
}
