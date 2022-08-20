using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Curiosidades : MonoBehaviour
{
    [SerializeField] private List<CuriosidadeScriptableObject> curiosidades;
    [SerializeField] private TMP_Text curiosidadeText;
    [SerializeField] private Image curiosidadeImage;

    private void OnEnable()
    {
        var range = Random.Range(0, curiosidades.Count);
        curiosidadeText.text = curiosidades[range].curiosidade;
        curiosidadeImage.sprite = curiosidades[range].imagem;
    }
    
    public void BackButton()
    {
        gameObject.SetActive(false);
    }
}
