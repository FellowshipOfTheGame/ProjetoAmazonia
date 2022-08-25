using UnityEngine;

public class Movimento : MonoBehaviour
{

    private MinigameManager minigameManager;
    public Animator animator;

    private float speed = 2f;

    public bool andar = false, bonus = false, paraFrente = true, terminou = false;
    public int perdeTurno = 0;
    public int remainingSteps = 0;

    public Casa casaAtual;
    public int qtdCasasAndar;
    private GameObject canvas, theCM;

    public AudioClip somDeAndar;
    public float volumeSomDeAndar = 1.0f;
    private EstadoMinigame lastMinigame;

    private GameManager theGM;
    public bool useShortcut;
    public Vector3 offset;
    public bool bonusForManyPlayers = false;
    

    private void Start()
    {
        minigameManager = FindObjectOfType<MinigameManager>();
        canvas = GameObject.Find("Canvas");
        theCM = GameObject.Find("CinemachineManager");
        theGM = FindObjectOfType<GameManager>();
        lastMinigame = EstadoMinigame.Nenhum;
    }

    // Update is called once per frame
    void Update()
    {
        if(andar)
            Andar();
        
        if(bonus)
            AndarMinigame();

    }

    private void Andar()
    {

        Vector3 proximaCasa;

        animator.SetBool("Andar", andar);

        if(qtdCasasAndar >= 0){
            remainingSteps = qtdCasasAndar;
            print($"Remaining {remainingSteps.ToString()}");

            if(casaAtual.anterior){
                proximaCasa = casaAtual.transform.position + offset;
            }else{
                proximaCasa = casaAtual.transform.position;
            }

            transform.position = Vector2.MoveTowards(transform.position, proximaCasa, speed * Time.deltaTime);

            if(Vector2.Distance(transform.position, proximaCasa) < 0.0001f){
                
                if (AudioManager.Instance && qtdCasasAndar > 0)
                    AudioManager.Instance.PlaySoundEffect(somDeAndar, volumeSomDeAndar);

                if(casaAtual.tipoDaCasa == EstadoMinigame.ParadaObrigatoria && casaAtual.playersWhoWereStopped.Count == 0) {
                    casaAtual.playersWhoWereStopped.Add(this);
                    casaAtual.SetUsed();


                    Debug.Log("Parada Obrigatória!");
                    minigameManager.ComecarParadaObrigatoria();
                    lastMinigame = EstadoMinigame.ParadaObrigatoria;
                    qtdCasasAndar = -2;


                }else if(casaAtual.tipoDaCasa == EstadoMinigame.PedagioOnca && !casaAtual.playersWhoWereStopped.Contains(this)) {
                    casaAtual.playersWhoWereStopped.Add(this);

                    Debug.Log("Pedágio da onça!");
                    minigameManager.ComecarPedagioOnca();
                    lastMinigame = EstadoMinigame.PedagioOnca;
                    qtdCasasAndar = -2;

                }else{

                    if(casaAtual.proxima){
                        if (useShortcut && casaAtual.bifurcacao && casaAtual.atalho)
                        {
                            useShortcut = false;
                            casaAtual = casaAtual.atalho;
                        }
                        else
                        {
                            casaAtual = casaAtual.proxima;
                        }

                        theGM.ChangeOrderInLayer();
                        qtdCasasAndar -= 1;

                    }else{
                        if(!terminou)
                            qtdCasasAndar = -3;
                        else qtdCasasAndar = -4;
                    }

                }

            }

        }else{

            if(qtdCasasAndar == -1){
                casaAtual = casaAtual.anterior;
                TipoDaCasa();
            }else if(qtdCasasAndar == -3){
                terminou = true;
                theGM.Chegada(); // Salvar posição que chegou no vetor do GameManager
            }

            andar = false;
            animator.SetBool("Andar", andar);
            
            if(terminou){
                theGM.ChangePlayer();
            }
            
        }

    }

    private void TipoDaCasa(){
        switch(casaAtual.tipoDaCasa){
            case EstadoMinigame.Forca:
                Debug.Log("Forca!");
                minigameManager.ComecarForcaMinigame();
                lastMinigame = EstadoMinigame.Forca;
                break;
            case EstadoMinigame.Memoria:
                Debug.Log("Memória!");
                minigameManager.ComecarMemoriaMinigame();
                lastMinigame = EstadoMinigame.Memoria;
                break;
            case EstadoMinigame.QualAnimal:
                Debug.Log("Qual é o animal?!");
                minigameManager.ComecarQualAnimalMinigame();
                lastMinigame = EstadoMinigame.QualAnimal;
                break;
            case EstadoMinigame.QuebraCabeca:
                Debug.Log("Quebra-cabeça!");
                minigameManager.ComecarQuebraCabecaMinigame();
                lastMinigame = EstadoMinigame.QuebraCabeca;
                break;
            case EstadoMinigame.QuizVF:
                Debug.Log("QuizVF!");
                minigameManager.ComecarQuizVFMinigame();
                lastMinigame = EstadoMinigame.QuizVF;
                break;
            case EstadoMinigame.SorteReves:
                Debug.Log("Sorte ou revés!");
                minigameManager.ComecarSorteRevesMinigame();
                lastMinigame = EstadoMinigame.SorteReves;
                break;
            case EstadoMinigame.PerdaTurno:
                // Só deve funcionar para jogos com mais de um player
                // Deve desativar quando só restar um player jogando
                if(theGM.qtdPlayers != 1 || theGM.rank != (theGM.qtdPlayers - 1)){
                    Debug.Log("Perda de turno");
                    minigameManager.ComecarPerdaTurno();
                    lastMinigame = EstadoMinigame.PerdaTurno;
                }else{
                    theGM.ChangePlayer();
                }
                break;
            case EstadoMinigame.Curiosidades:
                Debug.Log("Curiosidades!");
                minigameManager.ComecarCuriosidades();
                lastMinigame = EstadoMinigame.Curiosidades;
                break;
            default:
                theGM.ChangePlayer();
                break;
        }
    }

    public void AndarMinigame(){

        Vector3 proximaCasa = new Vector3(0,0,0);

        animator.SetBool("Andar", bonus);

        if(qtdCasasAndar >= 0){
            remainingSteps = qtdCasasAndar;
            print($"Remaining {remainingSteps.ToString()}");

            if(casaAtual.anterior){
                proximaCasa = casaAtual.transform.position + offset;
            }else{
                proximaCasa = casaAtual.transform.position;
            }

            transform.position = Vector2.MoveTowards(transform.position, proximaCasa, speed * Time.deltaTime);

            if(Vector2.Distance(transform.position, proximaCasa) < 0.0001f){
                if (AudioManager.Instance && qtdCasasAndar > 0)
                    AudioManager.Instance.PlaySoundEffect(somDeAndar, volumeSomDeAndar);

                if(paraFrente){
                    if(casaAtual.proxima){
                        if (useShortcut && casaAtual.bifurcacao && casaAtual.atalho)
                        {
                            useShortcut = false;
                            casaAtual = casaAtual.atalho;
                        }
                        else
                        {
                            casaAtual = casaAtual.proxima;
                        }
                        qtdCasasAndar -= 1;
                    }
                    else{
                        if(!terminou)
                            qtdCasasAndar = -3;
                        else qtdCasasAndar = -4;
                    }
                }else{ 
                    if (casaAtual.anterior)
                    {
                        casaAtual = casaAtual.anterior;
                        qtdCasasAndar -= 1;
                    }
                    else
                        qtdCasasAndar = -1;
                    
                }
                
            }

        }
        else
        {

            if (paraFrente)
            {
                if (qtdCasasAndar == -1)
                {
                    if(casaAtual.bifurcacao && lastMinigame == EstadoMinigame.PedagioOnca){
                        casaAtual = casaAtual.atalho;
                    }else casaAtual = casaAtual.anterior;
                }
                else if (qtdCasasAndar == -3)
                {
                    terminou = true;
                    theGM.Chegada(); // Salvar posição que chegou no vetor do GameManager
                }
            }
            else
            {
                casaAtual = casaAtual.proxima;
            }


            //casaAtual = casaAtual.anterior;
            bonus = false;
            animator.SetBool("Andar", bonus);

            if (bonusForManyPlayers)
                theGM.ContinueBonusForManyPlayers();
            else
                theGM.ChangePlayer();

            bonusForManyPlayers = false;

        }
    }
}
