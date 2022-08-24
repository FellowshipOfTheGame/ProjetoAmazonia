using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Curiosidades : MonoBehaviour
{
    [SerializeField] CuriosidadesContent curiosidadesContent;
    [SerializeField] private TMP_Text curiosidadeText;
    [SerializeField] private Image curiosidadeImage;
    
    private GameManager _gameManager;

    private void Awake()
    {
        _gameManager = FindObjectOfType<GameManager>();
    }

    private void OnEnable()
    {
        CuriosidadeScriptableObject selectedCuriosity = curiosidadesContent.GetRandomCuriosity();
        curiosidadeText.text = selectedCuriosity.curiosidade;
        curiosidadeImage.sprite = selectedCuriosity.imagem;
    }
    
    public void BackButton()
    {
        _gameManager.ChangePlayer();
        gameObject.SetActive(false);
    }
}
