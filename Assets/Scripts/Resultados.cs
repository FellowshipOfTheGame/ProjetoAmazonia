using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Resultados : MonoBehaviour
{
    [SerializeField] private TMP_Text results;
    [SerializeField] private TMP_Text imageTitle;
    [SerializeField] private Image image;
    
    public Button backButton;

    private readonly Color _invisibleImageColor = new Color(0, 0, 0, 0);
    private Color visibleImageColor = Color.white;

    private void Awake()
    {
        backButton.onClick.AddListener(delegate { gameObject.SetActive(false); });
    }

    private void OnEnable() 
    {
        image.sprite = null;
        results.SetText("");
    }

    private void OnDestroy()
    {
        backButton.onClick.RemoveAllListeners();
    }
    
    public void SetText(string text)
    {
        results.SetText(text);
    }

    public void SetImage(Sprite sprite, string title = "")
    {
        imageTitle.SetText(title);
        image.sprite = sprite;
        image.color = visibleImageColor;
    }
}
