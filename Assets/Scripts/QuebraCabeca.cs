using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

public class QuebraCabeca : MonoBehaviour
{
    [SerializeField] QuebraCabecaMinigame quebraCabecaMinigame;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text playerTurnText;

    [SerializeField] private AudioClip somQuebraCabecaCorreto;
    [SerializeField] private AudioClip somQuebraCabecaErrado;
    [SerializeField] private float volumeQuebraCabecaFinal = 1.0f;


    public static bool ganhou;
    
    private Peca[] _pecas;
    private GameObject[] _pecasGameObjects;
    private Image[] _pecasImages;
    private RectTransform[] _pecasRectTransforms;
    
    private Resultados _resultados;
    private Dado _dado;
    private GameManager _gameManager;
    [SerializeField] GameObject decoration;

    private int _numeroDeCasasAndar;
    public static int _pecasCorretas;
    private int _player;
    private float _tempoRestante;
    private bool _pararTempo;
    private bool _showResults;

    void Awake()
    {
        _pecas = FindObjectsOfType<Peca>();
        _dado = FindObjectOfType<Dado>(true);
        _gameManager = FindObjectOfType<GameManager>();
        int pecasLength = _pecas.Length;
        _pecasGameObjects = new GameObject[pecasLength];
        _pecasRectTransforms = new RectTransform[pecasLength];
        _pecasImages = new Image[pecasLength];
        _resultados = FindObjectOfType<Resultados>(true);
        _resultados.backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });


        for (int i = 0; i < pecasLength; i++)
        {
            _pecasGameObjects[i] = _pecas[i].gameObject;
            _pecasRectTransforms[i] = _pecasGameObjects[i].GetComponent<RectTransform>();
            _pecasImages[i] = _pecasGameObjects[i].GetComponent<Image>();
        }
        
        foreach (Peca peca in _pecas)
        {
            peca.OnChanged += VerificarAcerto;
            peca.OnRelease += VerifyPieceOverMouseDrag;
            peca.SwapPieces += Swap;
        }
    }

    private void OnEnable()
    {
        quebraCabecaMinigame.GenerateGame();
        decoration.SetActive(true);

        _numeroDeCasasAndar = 0;
        ganhou = false;
        _pecasCorretas  = 0;
        
        _player = _dado ? _dado.jogador : 0;
        
        playerTurnText.text = $"Vez do jogador {(_player + 1).ToString()}";

        for (int i = 0 ; i < _pecas.Length; i++)
        {
            _pecasImages[i].sprite = quebraCabecaMinigame.selectedLivingBeing.puzzlePhotoPieces[_pecas.Length - i -1];
        }
        
        
        _tempoRestante = quebraCabecaMinigame.timeLimitInSeconds;

        foreach (Peca peca in _pecas)
        {
            var pecaTransform = peca.transform;
            peca.indiceCorreto = GetSiblingIndex(pecaTransform, pecaTransform.parent);//peca.transform.GetSiblingIndex();
        }

        FisherYatesShuffle(_pecasGameObjects);
    }

    private void FixedUpdate()
    {
        /*
        foreach (var peca in _pecas)
        {
            if (peca.indiceCorreto == peca.indiceAtual &&
                Mathf.Abs(peca.gameObject.transform.rotation.eulerAngles.z) <= 0.01f)
            {
                peca.posicaoCorreta = true;
            }
            else
            {
                peca.posicaoCorreta = false;
            }   
        }*/
        
        VerificarAcerto();

        if (_tempoRestante > 0)
        {
            if (_pararTempo) return;
            
            _tempoRestante -= Time.fixedDeltaTime;
            MostrarTempo(_tempoRestante);
        }
        else if (!_resultados.gameObject.activeInHierarchy)
            ShowResults(win: false);
    }

    private void ShowResults(bool win)
    {
        decoration.SetActive(false);
        _resultados.gameObject.SetActive(true);
        
        if (win)
        {
            Debug.Log($"Jogador { _player.ToString() } ganhou!", this);
            _resultados.SetText(quebraCabecaMinigame.GetWinMessage(_player + 1));
            
            if (AudioManager.Instance)
                AudioManager.Instance.PlaySoundEffect(somQuebraCabecaCorreto, volumeQuebraCabecaFinal);
        }
        else
        {
            Debug.Log("Jogador perdeu", this);
            Debug.Log(quebraCabecaMinigame.GetLoseMessage());
            _resultados.SetText(quebraCabecaMinigame.GetLoseMessage());
            
            if (AudioManager.Instance)
                AudioManager.Instance.PlaySoundEffect(somQuebraCabecaErrado, volumeQuebraCabecaFinal);
        }

        _resultados.SetImage(quebraCabecaMinigame.selectedLivingBeing.photo, quebraCabecaMinigame.selectedLivingBeing.name);
    }

    private void OnDisable()
    {
        _pararTempo = false;
        _showResults = false;

        if (_gameManager)
        {
            _gameManager.BonusMinigame(_player, _numeroDeCasasAndar);
        }

        for (int i = 0; i < _pecas.Length; i++)
        {
            _pecas[i].posicaoCorreta = false;
            string pecaName = _pecas[i].gameObject.name;
            int pecaIndex = pecaName[pecaName.Length - 1] - '0';
            _pecas[i].transform.SetSiblingIndex(pecaIndex);
            _pecas[i].indiceCorreto = pecaIndex;
            //_pecas[i].transform.SetSiblingIndex(_pecas.Length - 1 - i);
            //_pecas[i].indiceCorreto = _pecas.Length - 1 - i;
            _pecas[i].transform.rotation = Quaternion.identity;
        }
    }

    private void OnDestroy()
    {
        foreach (Peca peca in _pecas)
        {
            peca.OnChanged -= VerificarAcerto;
            peca.OnRelease -= VerifyPieceOverMouseDrag;
            peca.SwapPieces -= Swap;
        }
    }

    private void VerificarAcerto()
    {
        //print($"{peca.name}: Indice Atual: {peca.indiceAtual.ToString()} Indice Correto: {peca.indiceCorreto.ToString()}");

        //print($"{peca.indiceCorreto == peca.indiceAtual} && { Mathf.Abs(peca.gameObject.transform.rotation.z) <= Mathf.Epsilon }");
        //print($"abs: {Mathf.Abs(peca.gameObject.transform.rotation.eulerAngles.z)} sem abs: {peca.gameObject.transform.rotation.eulerAngles.z}");
        /*
        if (peca.indiceCorreto == peca.indiceAtual &&
            Mathf.Abs(peca.gameObject.transform.rotation.eulerAngles.z) <= 0.01f)
        {
            if (!peca.posicaoCorreta)
            {
                _pecasCorretas++;
                peca.posicaoCorreta = true;
            }
        }
        else
        {
            if (peca.posicaoCorreta)
            {
                _pecasCorretas--;
                peca.posicaoCorreta = false;
            }
        }*/

        _pecasCorretas = 0;
        foreach (var peca in _pecas)
        {
            if (peca.posicaoCorreta)
                _pecasCorretas++;
        }

        //print(_pecasCorretas.ToString());
        print($"Pecas corretas: {_pecasCorretas.ToString()}");
        if (_pecasCorretas != _pecas.Length) return;

        _pararTempo = true;
        ganhou = true;
        _numeroDeCasasAndar = 2;
        
        if (_showResults) return;
        
        _showResults = true;
        ShowResults(win: true);
    }

    private void MostrarTempo(float tempoParaMostrar)
    {
        if (tempoParaMostrar < 0)
        {
            tempoParaMostrar = 0f;
        }

        float minutos = Mathf.FloorToInt(tempoParaMostrar / 60);
        float segundos = Mathf.CeilToInt(tempoParaMostrar % 60);
        // Se for usar milisegundos, trocar a linha acima para Mathf.FloorToInt()
        //float milisegundos = tempoParaMostrar % 1 * 1000;

        //timerText.text = string.Format("{0:00}:{1:00}:{2:000}", minutos, segundos, milisegundos);
        timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }

    private void FisherYatesShuffle(GameObject[] array)
    {
        int tamanho = array.Length;
        int randomRotationIndex;
        float[] rotations = { 90f, 180f, -90f };

        for (int i = 0; i < tamanho - 1; i++)
        {
            int r = i + Random.Range(0, tamanho - i);
            randomRotationIndex = Random.Range(0, rotations.Length);
            
            Transform transformI = _pecasGameObjects[i].transform;
            
            array[r].transform.SetSiblingIndex(i);
            transformI.SetSiblingIndex(r);
            _pecasRectTransforms[i].rotation = Quaternion.Euler(0f, 0f, rotations[randomRotationIndex]);
        }

        randomRotationIndex = Random.Range(0, rotations.Length);
        _pecasRectTransforms[tamanho - 1].rotation = Quaternion.Euler(0f, 0f, rotations[randomRotationIndex]);
    }

    private void Swap(int indexA, int indexB)
    {
        Transform transformChild = transform.GetChild(0);
        Transform transformB = transformChild.GetChild(indexB);
        Transform transformA = transformChild.GetChild(indexA);
        Peca pecaA = transformA.GetComponent<Peca>();
        Peca pecaB = transformB.GetComponent<Peca>();

        pecaA.indiceAtual = indexB;
        pecaB.indiceAtual = indexA;
        
        transformA.SetSiblingIndex(indexB);
        transformB.SetSiblingIndex(indexA);
        
        VerificarAcerto();
    }

    private int VerifyPieceOverMouseDrag(Vector3 pecaPosition)
    {
        EventSystem currentEventSystem = EventSystem.current;
        PointerEventData pointerEventData = new PointerEventData(currentEventSystem) { position = pecaPosition };
        List<RaycastResult> raycasts = new List<RaycastResult>();
        currentEventSystem.RaycastAll(pointerEventData, raycasts);
        
        //print($"Antes: { raycasts.Count.ToString() }");
        
        for (int i = 0; i < raycasts.Count; i++)
        {
            if (!raycasts[i].gameObject.CompareTag("Peca"))
            {
                raycasts.Remove(raycasts[i]);
                i--;
            }
        }

        //print($"Depois: { raycasts.Count.ToString() }");

        return raycasts.Count > 1 ? raycasts[1].gameObject.transform.GetSiblingIndex() : -1;
    }
    
    private int GetSiblingIndex(Transform child, Transform parent)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            if (child == parent.GetChild(i))
                return i;
        }
        Debug.LogWarning("Child doesn't belong to this parent.");
        return -1;
    }
}
