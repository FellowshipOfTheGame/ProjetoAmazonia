using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using System.Linq;
using TMPro;

public class Memoria : MonoBehaviour
{
    [SerializeField] private MemoriaMinigame memoriaMinigame;
    [SerializeField] private TMP_Text playerTurnText;
    [SerializeField] private TMP_Text animalNameText;
    [SerializeField] private GameObject cartaPrefab;
    [SerializeField] private GameObject gridLayoutGroup;
    
    [SerializeField] private AudioClip somVirarCarta;
    [SerializeField] private float volumeVirarCarta = 1.0f;
    
    [SerializeField] private AudioClip somCartaCorreta;
    [SerializeField] private AudioClip somCartaErrada;
    [SerializeField] private float volumeCartaFinal = 1.0f;

    private MemoryGameCard[] _cards;
    private Button[] _botoesCartas;
    
    private Resultados _resultados;
    private Dado _dado;
    private GameManager _gameManager;
    
    private int[] _ordemJogada;
    private bool _actionEnabled;
    
    private int _quantidadeCartas;
    private int _indicePrimeiraCartaAberta = -1;
    private int _jogador;
    private int _numeroDeCasasAndar;

    private void Awake()
    {
        _quantidadeCartas = memoriaMinigame.pairs * 2;
        _dado = FindObjectOfType<Dado>(true);
        _gameManager = FindObjectOfType<GameManager>();
        _cards = new MemoryGameCard[_quantidadeCartas];
        _botoesCartas = new Button[_quantidadeCartas];
        _resultados = FindObjectOfType<Resultados>(true);
        
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });

        for (int i = 0; i < _quantidadeCartas; i++)
        {
            _cards[i] = Instantiate(memoriaMinigame.card, gridLayoutGroup.transform, false).GetComponent<MemoryGameCard>();
            _botoesCartas[i] = _cards[i].GetComponent<Button>();

            int wtf = i;
            _botoesCartas[i].onClick.AddListener(delegate { ClickCarta(wtf); }); // ?????????????
        }
    }

    private void OnEnable()
    {
        animalNameText.SetText("");
        _actionEnabled = true;
        int playersCount;
        try
        {
            playersCount = PlayersData.instance.players.Count;
        }
        catch (NullReferenceException)
        {
            playersCount = 1;
        }

        memoriaMinigame.GenerateGame(playersCount);

        if (_ordemJogada == null)
        {
            _ordemJogada = new int[playersCount];
        
            for (int i = 0; i < playersCount; i++)
            {
                _ordemJogada[i] = i;
            }
        }

        _numeroDeCasasAndar = 0;
        
        for(int i = 0; i < _quantidadeCartas; i++)
        {
            _botoesCartas[i].interactable = true;
            int animalIndex = i / 2;
            CardType cardType = i % 2 == 0 ? CardType.Photo : CardType.Name;
            _cards[i].Initialize(memoriaMinigame.animals[animalIndex], cardType, memoriaMinigame.cardBack);
        }
        
        
        FisherYatesShuffle(_cards);
        
        _jogador = _dado ? _dado.jogador : 0;
        
        playerTurnText.text = $"Vez do jogador {(_jogador + 1).ToString()}";
        FisherYatesShuffle(_ordemJogada);
    }

    private void OnDestroy()
    {
        foreach (Button button in _botoesCartas) 
        {
            button.onClick.RemoveAllListeners();
        }
    }

    private void OnDisable()
    {
        if (_gameManager)
        {
            List<int> winners = memoriaMinigame.GetWinners();
            _gameManager.BonusForManyPlayers(winners, _numeroDeCasasAndar); 
        }
    }

    private void DesvirarCartas(int i, int j)
    {
        _cards[i].Hide();
        _cards[j].Hide();
        _botoesCartas[i].interactable = true;
        _botoesCartas[j].interactable = true;
        _indicePrimeiraCartaAberta = -1;
    }

    private void AbrirCarta(int indice)
    {
        _cards[indice].Show();
        _botoesCartas[indice].interactable = false;

        if (_cards[indice].type == CardType.Name)
            animalNameText.SetText(_cards[indice].animal.name);
        else
            animalNameText.SetText("");
    }

    private void ClickCarta(int indice)
    {
        if (!_actionEnabled) 
            return;
        
        AbrirCarta(indice);


        if (_indicePrimeiraCartaAberta == -1)
        {
            print($"setando indice primeira carta {indice.ToString()}");
            _indicePrimeiraCartaAberta = indice;


            AudioManager.Instance?.PlaySoundEffect(somVirarCarta, volumeCartaFinal);
        }
        else if (_cards[_indicePrimeiraCartaAberta].animal == _cards[indice].animal)
        {
            _actionEnabled = false;
            StartCoroutine(FlippedCorretCard(indice));
        }
        else
        {
            _actionEnabled = false;
            StartCoroutine(FlippedWrongCard(indice));
        }
    }

    private IEnumerator FlippedCorretCard(int secondCardIndex)
    {
        print("deu bom");
        memoriaMinigame.AddPoint(_jogador);
        yield return new WaitForSeconds(memoriaMinigame.timeToFlipCorrectCards);

        animalNameText.SetText(_cards[secondCardIndex].animal.name);
        _cards[_indicePrimeiraCartaAberta].ShowCompleteCard();
        _cards[secondCardIndex].ShowCompleteCard();

        _indicePrimeiraCartaAberta = -1;
        
        //se acabaram as cartas, mostrar resultados
        if (_botoesCartas.All(botaoCarta => !botaoCarta.interactable)) //copilot lindo
        {
            _numeroDeCasasAndar = memoriaMinigame.stepsToAdvance; 
            _resultados.gameObject.SetActive(true);
            _resultados.SetText(memoriaMinigame.GetWinMessage());
            _resultados.SetImage(memoriaMinigame.animals[0].photo, memoriaMinigame.animals[0].name);
        }

        AudioManager.Instance?.PlaySoundEffect(somCartaCorreta, volumeCartaFinal);
        _actionEnabled = true;
    }


    private IEnumerator FlippedWrongCard(int secondCardIndex)
    {
        yield return new WaitForSeconds(memoriaMinigame.timeToFlipWrongCards);

        DesvirarCartas(_indicePrimeiraCartaAberta, secondCardIndex);
        print("desvirando cartas");
        
        for (int i = 0; i < _ordemJogada.Length; i++)
        {
            if (_ordemJogada[i] != _jogador) continue;
            _jogador = _ordemJogada[(i + 1) % _ordemJogada.Length];
            break;
        }
        
        playerTurnText.text = $"Vez do jogador {(_jogador + 1).ToString()}";
        animalNameText.SetText("");

        AudioManager.Instance?.PlaySoundEffect(somCartaErrada, volumeCartaFinal);
        _actionEnabled = true;

    }

    private void FisherYatesShuffle(GameObject[] array)
    {
        int tamanho = array.Length;

        for (int i = 0; i < tamanho - 1; i++)
        {
            int r = i + Random.Range(0, tamanho - i);

            Transform transformI = array[i].transform;
            
            array[r].transform.SetSiblingIndex(i);
            transformI.SetSiblingIndex(r);
        }
    }

    private void FisherYatesShuffle(MemoryGameCard[] array)
    {
        int tamanho = array.Length;

        for (int i = 0; i < tamanho - 1; i++)
        {
            int r = i + Random.Range(0, tamanho - i);

            Transform transformI = array[i].transform;
            
            array[r].transform.SetSiblingIndex(i);
            transformI.SetSiblingIndex(r);
        }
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
