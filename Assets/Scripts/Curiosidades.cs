using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Curiosidades : MonoBehaviour
{
    [SerializeField] CuriosidadesContent curiosidadesContent;
    [SerializeField] private TMP_Text curiosidadeText;
    [SerializeField] private Image curiosidadeImage;

    private void OnEnable()
    {
        CuriosidadeScriptableObject selectedCuriosity = curiosidadesContent.GetRandomCuriosity();
        curiosidadeText.text = selectedCuriosity.curiosidade;
        curiosidadeImage.sprite = selectedCuriosity.imagem;
    }
    
    public void BackButton()
    {
        gameObject.SetActive(false);
    }
}
