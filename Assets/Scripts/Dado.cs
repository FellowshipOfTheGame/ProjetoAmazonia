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

    private void Start() {
        diceButton.image.sprite = dado[0];
    }

    public void DiceClick() {
        if(_coroutineAllowed){
            
            // Desabilitar botões
            map.interactable = false;

            StartCoroutine("JogarDado");

        }
    }

    private IEnumerator JogarDado(){
        
        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somDado, volumeDado);

        _coroutineAllowed = false;
        diceButton.interactable = false;
        int faceDado = 0;
            
        for(int i = 0; i <= 20; i++){
            faceDado = Random.Range(0,6);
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
