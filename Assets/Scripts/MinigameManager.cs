using UnityEngine;

public enum EstadoMinigame
{
    Nenhum = 0, QuebraCabeca = 1, Forca = 2, Quiz = 3, Memoria = 4, QualAnimal = 5, 
    SorteReves = 6, ParadaObrigatoria = 7, PedagioOnca = 8, PerdaTurno = 9, QuizVF = 10, Curiosidades = 11,
}

public class MinigameManager : MonoBehaviour
{
    public EstadoMinigame estadoMinigame = EstadoMinigame.Nenhum;
    [SerializeField] Quiz _quiz;
    private Memoria _memoria;
    private SorteReves _sorteReves;
    private QuebraCabeca _quebraCabeca;
    private Forca _forca;
    private Adivinhar _adivinharAnimalPlanta;
    private ParadaObrigatoria _paradaObrigatoria;
    private PedagioOnca _pedagioOnca;
    private PerdaTurno _perdaTurno;
    private Curiosidades _curiosidades;
    private Instructions _instructions;

    private void Awake()
    {
        // _quiz = FindObjectOfType<Quiz>(true); // Passado no inspector
        _memoria = FindObjectOfType<Memoria>(true);
        _sorteReves = FindObjectOfType<SorteReves>(true);
        _quebraCabeca = FindObjectOfType<QuebraCabeca>(true);
        _forca = FindObjectOfType<Forca>(true);
        _adivinharAnimalPlanta = FindObjectOfType<Adivinhar>(true);
        _paradaObrigatoria = FindObjectOfType<ParadaObrigatoria>(true);
        _pedagioOnca = FindObjectOfType<PedagioOnca>(true);
        _perdaTurno = FindObjectOfType<PerdaTurno>(true);
        _curiosidades = FindObjectOfType<Curiosidades>(true);
        _instructions = FindObjectOfType<Instructions>(true);
    }

    public void ComecarQuizMinigame(bool VF)
    {
        _quiz.isVF = VF;
        estadoMinigame = VF ? EstadoMinigame.Quiz : EstadoMinigame.QuizVF;
        _instructions.gameObject.SetActive(true);
        _quiz.gameObject.SetActive(true);
    }

    public void ComecarForcaMinigame()
    {
        estadoMinigame = EstadoMinigame.Forca;
        _instructions.gameObject.SetActive(true);
        _forca.gameObject.SetActive(true);
    }

    public void ComecarMemoriaMinigame()
    {
        estadoMinigame = EstadoMinigame.Memoria;
        _instructions.gameObject.SetActive(true);
        _memoria.gameObject.SetActive(true);
    }

    public void ComecarQuebraCabecaMinigame()
    {
        estadoMinigame = EstadoMinigame.QuebraCabeca;
        _instructions.gameObject.SetActive(true);
        _quebraCabeca.gameObject.SetActive(true);
    }

    public void ComecarQualAnimalMinigame()
    {
        estadoMinigame = EstadoMinigame.QualAnimal;
        _instructions.gameObject.SetActive(true);
        _adivinharAnimalPlanta.gameObject.SetActive(true);
    }

    public void ComecarSorteRevesMinigame()
    {
        estadoMinigame = EstadoMinigame.SorteReves;
        _instructions.gameObject.SetActive(true);
        _sorteReves.gameObject.SetActive(true);
    }
    public void ComecarParadaObrigatoria()
    {
        estadoMinigame = EstadoMinigame.ParadaObrigatoria;
        _instructions.gameObject.SetActive(true);
        _paradaObrigatoria.gameObject.SetActive(true);
    }

    public void ComecarPedagioOnca()
    {
        estadoMinigame = EstadoMinigame.PedagioOnca;
        _instructions.gameObject.SetActive(true);
        _pedagioOnca.gameObject.SetActive(true);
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
