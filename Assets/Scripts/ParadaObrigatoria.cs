using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private GameObject decoration;
    
    
    private MandatoryStopTopic _mandatoryStopTopic;

    private VideoPlayer _videoPlayer;
    private int _numeroDeCasasAndar;
    private int _randomQuestion;
    private int _correctAnswerIndex;
    private int _wrongAnswerIndex;
    private bool _isCorrect;
    private GameManager _gameManager;
    private Resultados _resultados;
    private TMP_Text[] _textButtons;

    private void Awake()
    {
        _gameManager = FindObjectOfType<GameManager>();
        _resultados = FindObjectOfType<Resultados>(true);
        _videoPlayer = GetComponentInChildren<VideoPlayer>();
        
        //if (Application.platform == RuntimePlatform.WebGLPlayer)
        //{
        _videoPlayer.aspectRatio = VideoAspectRatio.NoScaling;
        //}
        
        answerQuizButton.onClick.AddListener(AnswerQuizButtonClick);
        AwakeQuiz();
    }
    
    private void OnEnable()
    {
        foreach (Button button in buttons)
        {
            button.interactable = true;
        }
        
        _mandatoryStopTopic = mandatoryStops.GetRandomTopic();
        _mandatoryStopTopic.used = true;

        decoration.SetActive(true);
        topicText.SetText(_mandatoryStopTopic.title);
        continueButton.onClick.AddListener(ShowResults);

        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somParadaObrigatoria, volumeParadaObrigatoria);
        
        StartCoroutine(PrepareAndPlayVideo());
    }

    private void OnDisable()
    {
        _videoPlayer.Stop();
        _videoPlayer.frame = 0;

        AudioManager.Instance.IsPlayingVideo = false;

        videoCanvas.SetActive(true);
        quizCanvas.SetActive(false);
        
        if (_gameManager)
        {
            List<int> allPlayers = new List<int>();
            for (int playerId = 0; playerId <_gameManager.qtdPlayers; playerId++)
                allPlayers.Add(playerId);
                
            _gameManager.BonusForManyPlayers(allPlayers, _numeroDeCasasAndar);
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

    IEnumerator PrepareAndPlayVideo() 
    {
        _videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, _mandatoryStopTopic.videoName);
        if (!AudioManager.Instance) yield break;
        
        AudioSource videoAudioSource = AudioManager.Instance.GetSoundEffectSource();
        videoAudioSource.volume = 1.0f * AudioManager.Instance.GetSoundEffectsVolume();
        videoAudioSource.pitch = 1.0f;

        _videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        _videoPlayer.EnableAudioTrack(0, true);
        _videoPlayer.SetTargetAudioSource(0, videoAudioSource);

        _videoPlayer.Prepare();
        
        while(!_videoPlayer.isPrepared) {
            yield return null;
        }

        _videoPlayer.Play();
        AudioManager.Instance.IsPlayingVideo = true;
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
        _gameManager = FindObjectOfType<GameManager>();
        
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });

        for (int i = 0; i < buttons.Length; i++)
        {
            _textButtons[i] = buttons[i].transform.parent.GetComponentInChildren<TMP_Text>();
        }
    }
    
    private void EnableQuiz()
    {
        if (AudioManager.Instance)
            AudioManager.Instance.IsPlayingVideo = false;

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
        _numeroDeCasasAndar = 2;
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somRespostaCorreta, volumeSomResposta);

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
        _numeroDeCasasAndar = 0;
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somRespostaErrada, volumeSomResposta);
        
        foreach (var button in buttons)
        {
            button.interactable = false;
        }
        
        StartCoroutine(ShowAnswer());
    }

    private void ShowResults()
    {
        _resultados.gameObject.SetActive(true);
        decoration.SetActive(false);
        _resultados.SetImage(_mandatoryStopTopic.image);

        _resultados.SetText(_isCorrect
            ? $"Parabéns, vocês acertaram!! Todos andam {_numeroDeCasasAndar.ToString()} casas."
            : "Que pena, vocês não acertaram! Mais sorte da próxima vez.");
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
