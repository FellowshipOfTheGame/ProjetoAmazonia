using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuebraCabecaMinigame", menuName = "ScriptableObjects/Minigames/QuebraCabecaMinigame")]
public class QuebraCabecaMinigame : ScriptableObject
{
    [Header("Settings")]
    [SerializeField] LivingBeings livingBeings;
    public float timeLimitInSeconds;

    [Space(5)]
    [Header("Generated Game")]
    public LivingBeing selectedLivingBeing;

    [ContextMenu("Generate Game")]
    public void GenerateGame()
    {
        do 
        {
            selectedLivingBeing = livingBeings.GetRandomLivingBeing();
        } while (selectedLivingBeing.puzzlePhotoPieces.Length == 0);
    }
}
