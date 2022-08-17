using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Instructions : MonoBehaviour
{
    [SerializeField] private TMP_Text instructionsTMPText;
    [SerializeField] private Image image;
    [SerializeField] private Sprite quebraCabecaSprite;
    
    private EstadoMinigame _estadoMinigame;
    private MinigameManager _minigameManager;

    private void Awake()
    {
        _minigameManager = FindObjectOfType<MinigameManager>();
    }

    private void OnEnable()
    {
        switch (_minigameManager.estadoMinigame)
        {
            case EstadoMinigame.QuebraCabeca:
                instructionsTMPText.text = "Quebra-cabeça";
                OpaqueImage();
                image.sprite = quebraCabecaSprite;
                break;
            case EstadoMinigame.Forca:
                instructionsTMPText.text = "Forca";
                break;
            case EstadoMinigame.Quiz:
                instructionsTMPText.text = "Quiz";
                TransparentImage();
                break;
            case EstadoMinigame.Memoria:
                instructionsTMPText.text = "Memória";
                TransparentImage();
                break;
            case EstadoMinigame.QualAnimal:
                instructionsTMPText.text = "Qual Animal";
                TransparentImage();
                break;
            case EstadoMinigame.SorteReves:
                instructionsTMPText.text = "Sorte Reves";
                TransparentImage();
                break;
            case EstadoMinigame.ParadaObrigatoria:
                instructionsTMPText.text = "Parada";
                break;
            case EstadoMinigame.PedagioOnca:
                instructionsTMPText.text = "Pedagio";
                break;
            case EstadoMinigame.PerdaTurno:
                instructionsTMPText.text = "Perda de Turno";
                break;
            case EstadoMinigame.QuizVF:
                instructionsTMPText.text = "Quiz VF";
                break;
            case EstadoMinigame.Curiosidades:
                instructionsTMPText.text = "Curiosidades";
                break;
            case EstadoMinigame.Nenhum:
                throw new ArgumentNullException();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void TransparentImage()
    {
        image.color = new Color(1f, 1f, 1f, 0f);
    }
    
    private void OpaqueImage()
    {
        image.color = new Color(1f, 1f, 1f, 1f);
    }

    public void StartButton()
    {
        gameObject.SetActive(false);
    }
}
