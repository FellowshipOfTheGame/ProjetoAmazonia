using UnityEngine;

public enum EstadoMinigame
{
    Nenhum, QuebraCabeca, Forca, Memoria, QualAnimal, 
    SorteReves, ParadaObrigatoria, PedagioOnca, PerdaTurno, QuizVF, Curiosidades
}

public class MinigameManager : MonoBehaviour
{
    [SerializeField] private GameObject quizVF;
    [SerializeField] private GameObject pedagioOnca;
    [SerializeField] private GameObject memoriaInstructions;
    [SerializeField] private GameObject paradaObrigatoriaRevesInstructions;
    [SerializeField] private GameObject quebraCabecaInstructions;
    [SerializeField] private GameObject forcaInstructions;
    [SerializeField] private GameObject adivinharInstructions;
    
    public EstadoMinigame estadoMinigame = EstadoMinigame.Nenhum;
    
    private Memoria _memoria;
    private SorteReves _sorteReves;
    private QuebraCabeca _quebraCabeca;
    private Forca _forca;
    private Adivinhar _adivinharAnimalPlanta;
    private ParadaObrigatoria _paradaObrigatoria;
    private PerdaTurno _perdaTurno;
    private Curiosidades _curiosidades;
    private GameObject currentMinigame;

    private void Awake()
    {
        _memoria = FindObjectOfType<Memoria>(true);
        _sorteReves = FindObjectOfType<SorteReves>(true);
        _quebraCabeca = FindObjectOfType<QuebraCabeca>(true);
        _forca = FindObjectOfType<Forca>(true);
        _adivinharAnimalPlanta = FindObjectOfType<Adivinhar>(true);
        _paradaObrigatoria = FindObjectOfType<ParadaObrigatoria>(true);
        _perdaTurno = FindObjectOfType<PerdaTurno>(true);
        _curiosidades = FindObjectOfType<Curiosidades>(true);
        Input.multiTouchEnabled = false;
    }

    public void StartCurrentMinigame()
    {
        currentMinigame.SetActive(true);
    }

    public void ComecarQuizVFMinigame()
    {
        estadoMinigame = EstadoMinigame.QuizVF;
        quizVF.SetActive(true);
    }

    public void ComecarForcaMinigame()
    {
        estadoMinigame = EstadoMinigame.Forca;
        forcaInstructions.SetActive(true);
        currentMinigame = _forca.gameObject;
        // _forca.gameObject.SetActive(true);
    }

    public void ComecarMemoriaMinigame()
    {
        estadoMinigame = EstadoMinigame.Memoria;
        memoriaInstructions.SetActive(true);
        currentMinigame = _memoria.gameObject;
        // _memoria.gameObject.SetActive(true);
    }

    public void ComecarQuebraCabecaMinigame()
    {
        estadoMinigame = EstadoMinigame.QuebraCabeca;
        quebraCabecaInstructions.SetActive(true);
        currentMinigame = _quebraCabeca.gameObject;
        // _quebraCabeca.gameObject.SetActive(true);
    }

    public void ComecarQualAnimalMinigame()
    {
        estadoMinigame = EstadoMinigame.QualAnimal;
        adivinharInstructions.SetActive(true);
        currentMinigame = _adivinharAnimalPlanta.gameObject;
        // _adivinharAnimalPlanta.gameObject.SetActive(true);
    }

    public void ComecarSorteRevesMinigame()
    {
        estadoMinigame = EstadoMinigame.SorteReves;
        _sorteReves.gameObject.SetActive(true);
    }
    public void ComecarParadaObrigatoria()
    {
        estadoMinigame = EstadoMinigame.ParadaObrigatoria;
        paradaObrigatoriaRevesInstructions.SetActive(true);
        currentMinigame = _paradaObrigatoria.gameObject;
        // _paradaObrigatoria.gameObject.SetActive(true);
    }

    public void ComecarPedagioOnca()
    {
        estadoMinigame = EstadoMinigame.PedagioOnca;
        pedagioOnca.SetActive(true);
    }

    public void ComecarPerdaTurno(){
        estadoMinigame = EstadoMinigame.PerdaTurno;
        _perdaTurno.gameObject.SetActive(true);
    }
    
    public void ComecarCuriosidades(){
        estadoMinigame = EstadoMinigame.Curiosidades;
        _curiosidades.gameObject.SetActive(true);
    }
}
