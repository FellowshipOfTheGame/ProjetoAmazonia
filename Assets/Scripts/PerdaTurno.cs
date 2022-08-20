using UnityEngine;
using TMPro;

public class PerdaTurno : MonoBehaviour
{   
    [SerializeField] SorteOuRevesContent sorteOuRevesContent;
    public TextMeshProUGUI texto;
    private GameManager theGM;
    int player;

    [SerializeField] private AudioClip somPerdaTurno;
    [SerializeField] private float volumePerdaTurno = 1.0f;

    private void Awake()
    {
        theGM = FindObjectOfType<GameManager>();
    }

    private void OnEnable(){
        SorteRevesScriptableObject reves = sorteOuRevesContent.GetRandomReves();
        texto.text = reves.texto;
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
