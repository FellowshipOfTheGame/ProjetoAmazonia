using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    private int _bonusForManyPlayersIndex;
    private int _bonusValueForManyPlayers;
    //private List<int> playerListBonusForManyPlayers;

    public PlayersData playersData;
    public CameraMove cameraMove;
    private GameObject[] _partida;
    private static GameObject _player1, _player2, _player3;
    public GameObject personagem1, personagem2, personagem3;
    private GameObject _prefab, _canvas;

    public GameObject telaJogadorVez;

    [SerializeField]
    private Button map;

    public static int dado, player;

    public int rank;

    private int[] _ordemChegada, _personagensEscolhidos;

    public static Movimento[] movimentoJogadores;

    public TMP_Text mensagemTurno;

    [SerializeField] private GameObject dadoNovo;
    private Dado _dadoNovoScript;
    public int qtdPlayers;

    private PainelResultado _painelResultado;

    void Awake(){
        
        cameraMove = FindObjectOfType<CameraMove>();
        _canvas = GameObject.Find("Canvas");
        _partida = GameObject.FindGameObjectsWithTag("Partida");
        map.interactable = false;
        _painelResultado = _canvas.GetComponent<PainelResultado>();
        _dadoNovoScript = dadoNovo.GetComponent<Dado>();
    }

    void Start() {
        
        playersData = PlayersData.instance;
        DefinirPersonagens();
        player = _dadoNovoScript.jogador;
        dado = 0;
        rank = 0;
        
        StartCoroutine(ShowDice());

    }

   
    private void DefinirPersonagens(){
        
        qtdPlayers = playersData.players.Count;
        _ordemChegada = new int[qtdPlayers];
        _personagensEscolhidos = new int[qtdPlayers];
        movimentoJogadores = new Movimento[qtdPlayers];

        for(int i = 0; i < qtdPlayers; i++){

            Debug.Log(playersData.players[i].character.ToString());
            _personagensEscolhidos[i] = playersData.players[i].character;

            switch(playersData.players[i].character){

                case 0:
                    _prefab = Instantiate(personagem1, _partida[i].transform.position, Quaternion.identity);
                    _player1 = _prefab;
                    _player1.name = "Player 1";
                    movimentoJogadores[i] = _player1.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = Vector3.zero;
                    cameraMove.p1Cam.Follow = _player1.transform;
                    break;
                case 1:
                    _prefab = Instantiate(personagem2, _partida[i].transform.position, Quaternion.identity);
                    _player2 = _prefab;
                    _player2.name = "Player 2";
                    movimentoJogadores[i] = _player2.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = new Vector3(0.7f, 0, 0);
                    cameraMove.p2Cam.Follow = _player2.transform;
                    break;
                case 2:
                    _prefab = Instantiate(personagem3, _partida[i].transform.position, Quaternion.identity);
                    _player3 = _prefab;
                    _player3.name = "Player 3";
                    movimentoJogadores[i] = _player3.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = new Vector3(-0.7f, 0, 0);
                    cameraMove.p3Cam.Follow = _player3.transform;
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException();
            }
            /*
            switch(i){

                case 0:
                    _player1 = _prefab;
                    _player1.name = "Player 1";
                    movimentoJogadores[i] = _player1.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = Vector3.zero;
                    cameraMove.p1Cam.Follow = _player1.transform;
                    break;
                case 1:
                    _player2 = _prefab;
                    _player2.name = "Player 2";
                    movimentoJogadores[i] = _player2.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = new Vector3(0.7f, 0, 0);
                    cameraMove.p2Cam.Follow = _player2.transform;
                    break;
                case 2:
                    _player3 = _prefab;
                    _player3.name = "Player 3";
                    movimentoJogadores[i] = _player3.GetComponent<Movimento>();
                    movimentoJogadores[i].casaAtual = _partida[i].GetComponent<Casa>();
                    movimentoJogadores[i].andar = false;
                    movimentoJogadores[i].offset = new Vector3(-0.7f, 0, 0);
                    cameraMove.p3Cam.Follow = _player3.transform;
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException();
            }*/
        }
    }

    public static void MoverJogador(int jogador)
    {

        switch (jogador)
        {

            case 0:
                movimentoJogadores[jogador].qtdCasasAndar = dado;
                movimentoJogadores[jogador].andar = true;
                break;
            
            case 1:
                movimentoJogadores[jogador].qtdCasasAndar = dado;
                movimentoJogadores[jogador].andar = true;
                break;

            case 2:
                movimentoJogadores[jogador].qtdCasasAndar = dado;
                movimentoJogadores[jogador].andar = true;
                break;
        }
    }

    public void ChangePlayer(){

        if(rank != playersData.players.Count){
            _dadoNovoScript.jogador = (player + 1) % playersData.players.Count;
            player = _dadoNovoScript.jogador;

            if(movimentoJogadores[player].perdeTurno > 0){
                movimentoJogadores[player].perdeTurno = 0;
                ChangePlayer();
                return;
                //dadoNovo.GetComponent<Dado>().jogador = (player + 1) % thePD.players.Count;
                //player = dadoNovo.GetComponent<Dado>().jogador;
            }

            if(movimentoJogadores[player].terminou){

                ChangePlayer();
                return;
                //dadoNovo.GetComponent<Dado>().jogador = (player + 1) % thePD.players.Count;
                //player = dadoNovo.GetComponent<Dado>().jogador;

            }
            
            cameraMove.SwitchCamera(player);
            StartCoroutine(ShowDice());
        }

    }


    private IEnumerator ShowDice()
    {
        yield return new WaitForSeconds(1.5f);

        mensagemTurno.text = $"Sua vez, Jogador {(player+1).ToString()}!";
        telaJogadorVez.SetActive(true);

        dadoNovo.SetActive(true);

        // Reabilitar botões
        map.interactable = true;
    }

    public GameObject GetPlayer(int id)
    {
        switch (id)
        {
            case 0:
                return _player1;   

            case 1:
                return _player2;   

            case 2:
                return _player3;   

            default:
                return null;
        }
    }

    public void BonusForManyPlayers(List<int> players, int bonus)
    {
        //playerListBonusForManyPlayers = players;
        _bonusForManyPlayersIndex = -1;
        _bonusValueForManyPlayers = bonus;
        ContinueBonusForManyPlayers();
    }

    public void ContinueBonusForManyPlayers()
    {
        GameObject thisPlayer = GetPlayer(++_bonusForManyPlayersIndex);
        
        if (!thisPlayer)
            ChangePlayer();
        else
        {
            Movimento movimento = movimentoJogadores[_bonusForManyPlayersIndex];
            cameraMove.SwitchCamera(_bonusForManyPlayersIndex);
            movimento.paraFrente = _bonusValueForManyPlayers >= 0;
            movimento.bonus = true;
            movimento.bonusForManyPlayers = true;
            movimento.useShortcut = false;
            movimento.qtdCasasAndar = movimento.remainingSteps + _bonusValueForManyPlayers;
        }
    }

    public void BonusMinigame(int jogador, int numCasasAndar, bool useShortcut = false, bool useRemainingSteps = true)
    {
        switch (jogador)
        {
            case 0:
                cameraMove.SwitchCamera(jogador);
                movimentoJogadores[jogador].paraFrente = numCasasAndar >= 0;
                print("Qtd a andar: " + movimentoJogadores[jogador].qtdCasasAndar );
                movimentoJogadores[jogador].bonus = true;
                movimentoJogadores[jogador].useShortcut = useShortcut;
                movimentoJogadores[jogador].qtdCasasAndar = (useRemainingSteps ? movimentoJogadores[jogador].remainingSteps : 0) + Mathf.Abs(numCasasAndar);
                break;
            
            case 1:
                cameraMove.SwitchCamera(jogador);
                movimentoJogadores[jogador].paraFrente = numCasasAndar >= 0;
                movimentoJogadores[jogador].bonus = true;
                movimentoJogadores[jogador].useShortcut = useShortcut;
                movimentoJogadores[jogador].qtdCasasAndar = (useRemainingSteps ? movimentoJogadores[jogador].remainingSteps : 0) +Mathf.Abs(numCasasAndar);
                break;

            case 2:
                cameraMove.SwitchCamera(jogador);
                movimentoJogadores[jogador].paraFrente = numCasasAndar >= 0;
                movimentoJogadores[jogador].bonus = true;
                movimentoJogadores[jogador].useShortcut = useShortcut;
                movimentoJogadores[jogador].qtdCasasAndar = (useRemainingSteps ? movimentoJogadores[jogador].remainingSteps : 0) +  Mathf.Abs(numCasasAndar);
                break;
        }
        
    }

    private void FimDeJogo(int[] thisOrdemChegada){

        // Desativar botões de jogo
        map.interactable = false;

        // Atualizar informações do painel de resultado        

        _painelResultado.UpdateResultados(thisOrdemChegada, _personagensEscolhidos, playersData.players.Count);

        // Mostrar resultados
        _painelResultado.ShowResultado();
    }

    public void Chegada(){

        Debug.Log(rank.ToString());
        Debug.Log(playersData.players.Count.ToString());
        _ordemChegada[rank] = player + 1;
        rank += 1;

        if(rank == qtdPlayers){
            FimDeJogo(_ordemChegada);
        }
    }
}
