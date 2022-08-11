using UnityEngine;
using UnityEngine.UI;

public class PerdaTurno : MonoBehaviour
{   

    private string[] mensagens = {"Depois de comer seu lanche, você não recolheu seu lixo, poluindo a floresta...\nVamos parar um pouquinho para refletir sobre essa atitude!!",
                                    "Calma lá, explorador!!!\n Vamos parar um poquinho para apreciar a natureza!!"};
    public Text texto;
    private Dado dado;
    private GameManager theGM;
    int player;

    [SerializeField] private AudioClip somPerdaTurno;
    [SerializeField] private float volumePerdaTurno = 1.0f;

    private void Awake()
    {
        dado = FindObjectOfType<Dado>();
        theGM = FindObjectOfType<GameManager>();
    }

    private void OnEnable(){
        texto.text = mensagens[Random.Range(0,2)];
        player = GameManager.player;
        Debug.Log(player);
        AudioManager.Instance?.PlaySoundEffect(somPerdaTurno, volumePerdaTurno);
    }

    public void FecharMensagem(){

        Debug.Log(player);
        theGM.jogadores[player].perdeTurno = 1;
        theGM.ChangePlayer();
        gameObject.SetActive(false);

    }

}
