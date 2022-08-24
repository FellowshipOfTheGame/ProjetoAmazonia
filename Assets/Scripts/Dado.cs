using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dado : MonoBehaviour
{

    public Sprite[] dado;
    public int jogador = 0;
    private bool _coroutineAllowed = true;
    [SerializeField] private Button map;
    public GameObject telaJogadorVez;

    [SerializeField] private AudioClip somDado;
    [SerializeField] private float volumeDado = 1.0f;
    [SerializeField] Button diceButton;
    private int[] _weights = new int[] {3,3,3,3,1,1};
    private int _totalWeight;
    private int _randWeightValue;

    private void Start() {
        diceButton.image.sprite = dado[0];
        _totalWeight = 14;
        _randWeightValue = 0;
    }

    public void DiceClick() {
        if(_coroutineAllowed){
            
            // Desabilitar botões
            map.interactable = false;

            StartCoroutine("JogarDado");

        }
    }

    private int RandomWeightedChoice(){
        
        int i = 0;

        _randWeightValue = Random.Range(1,_totalWeight);
        for(i = 0; i < 6; i++){
            if(_randWeightValue < _weights[i]){
                return i;
            }
            _randWeightValue -= _weights[i];
        }
        
        return i;

    }

    private IEnumerator JogarDado(){
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somDado, volumeDado);

        _coroutineAllowed = false;
        diceButton.interactable = false;
        int faceDado = 0;
            
        for(int i = 0; i <= 20; i++){
            faceDado = RandomWeightedChoice();
            diceButton.image.sprite = dado[faceDado];
            yield return new WaitForSeconds(0.05f);
        }

        GameManager.dado = faceDado + 1;
        yield return new WaitForSeconds(2f);
        telaJogadorVez.SetActive(false);
        gameObject.SetActive(false);
        _coroutineAllowed = true;
        diceButton.interactable = true;

        switch (jogador)
        {
            case 0:
                GameManager.MoverJogador(jogador);
                break;
            case 1:
                GameManager.MoverJogador(jogador);
                break;
            case 2:
                GameManager.MoverJogador(jogador);
                break;
        }
    }

}
