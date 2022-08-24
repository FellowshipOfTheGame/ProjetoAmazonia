using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PainelResultado : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    
    public GameObject resultados;
    public TMP_Text[] players;
    [SerializeField] GameObject[] positions;
    public Sprite[] personagens;
    public Image[] images;
    private SceneTransition backMenu;

    private void Start()
    {
        backMenu = SceneTransition.instance;
    }

    public void UpdateResultados(int[] ordemChegada, int[] personagensEscolhidos, int qtdPlayers){
              
        for (int i = 0; i < 3; i++)
        {

            Debug.Log(i);

            if (i >= qtdPlayers)
                positions[i].SetActive(false);
            else
            {
                players[i].SetText($"Jogador {(ordemChegada[i] + 1)}");
                Debug.Log(ordemChegada[i] + 1);
                images[i].sprite = personagens[personagensEscolhidos[ordemChegada[i]]];
            }
        }
    }

    public void ShowResultado()
    {

        pauseButton.interactable = false;
        resultados.SetActive(true);
    }

    public void MenuPrincipal(){

        backMenu.LoadScene("Menu");
    }
}
