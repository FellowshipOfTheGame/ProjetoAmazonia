using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuebraCabecaMinigame", menuName = "ScriptableObjects/Minigames/QuebraCabecaMinigame")]
public class QuebraCabecaMinigame : ScriptableObject
{
    [Header("Settings")]
    [SerializeField] LivingBeings livingBeings;
    public float timeLimitInSeconds = 30;
    public int stepsToAdvance = 2;
    [TextArea][SerializeField] string winMessage = "Parabéns, jogador {0}, você montou o quebra-cabeça de {1}!! Avance {2} casas.";
    [TextArea][SerializeField] string loseMessage = "Que pena, você não conseguiu montar o quebra-cabeça de {0}. Mais sorte da próxima vez!";

    [Space(5)]
    [Header("Generated Game")]
    public LivingBeing selectedLivingBeing;

    [ContextMenu("Generate Game")]
    public void GenerateGame()
    {
        do 
        {
            selectedLivingBeing = livingBeings.GetRandomLivingBeing();
        } while (selectedLivingBeing.puzzlePhotoPieces != null && selectedLivingBeing.puzzlePhotoPieces.Length == 0);
    }

    public string GetWinMessage(int playerNumber)
    {
        return String.Format(winMessage, playerNumber.ToString(), selectedLivingBeing.name.ToLower(), stepsToAdvance.ToString());
    }

    public string GetLoseMessage()
    {
        return String.Format(loseMessage, selectedLivingBeing.name.ToLower());
    }
}
