using UnityEngine;
using TMPro;

public class PerdaTurno : MonoBehaviour
{   
    [SerializeField] SorteOuRevesContent sorteOuRevesContent;
    public TextMeshProUGUI texto;
    private GameManager _gameManager;
    private int _player;

    [SerializeField] private AudioClip somPerdaTurno;
    [SerializeField] private float volumePerdaTurno = 1.0f;

    private void Awake()
    {
        _gameManager = FindObjectOfType<GameManager>();
    }

    private void OnEnable(){
        SorteRevesScriptableObject reves = sorteOuRevesContent.GetRandomReves();
        texto.text = reves.texto;
        _player = GameManager.player;
        Debug.Log(_player);
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somPerdaTurno, volumePerdaTurno);
    }

    public void FecharMensagem(){

        Debug.Log(_player);
        GameManager.movimentoJogadores[_player].perdeTurno = 1;
        _gameManager.ChangePlayer();
        gameObject.SetActive(false);

    }

}
