using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System.Globalization;

[CreateAssetMenu(fileName = "ForcaMinigame", menuName = "ScriptableObjects/Minigames/ForcaMinigame")]
public class ForcaMinigame : ScriptableObject	
{
    [Header("Settings")]
    [SerializeField] LivingBeings livingBeings;
    public int maxErrors = 6;
    public int stepsToAdvance = 2;
    [TextArea][SerializeField] string winMessage = "Parabéns, jogador {0}, você acertou o nome de {1}, veja a foto dela ao lado!! Avance {2} casas.";
    [TextArea][SerializeField] string loseMessage = "Que pena, ninguém conseguiu acertar! O nome do animal era {0}. Veja sua foto ao lado. Mais sorte da próxima vez!";


    [Space(5)]
    [Header("Generated Game")]
    public Animal animal;
    public string capitalizedWord;

    // TODO: Initialize those variables and use here?
    // public string wordInASCII;
    // public char[] dashedWord;

    [ContextMenu("Generate Game")]
    public void GenerateGame()
    {
        animal = livingBeings.GetRandomAnimal();
        capitalizedWord = animal.name.ToUpper();
    }

    public string GetWinMessage(int playerNumber)
    {
        return String.Format(winMessage, playerNumber.ToString(), animal.name.ToLower(), stepsToAdvance.ToString());
    }

    public string GetLoseMessage()
    {
        return String.Format(loseMessage, animal.name.ToLower());
    }

    // private static string ConvertToASCII(string originalWord)
    // {
    //     return new string(
    //         originalWord  
    //         .Normalize(NormalizationForm.FormD)  
    //         .Where(ch => char.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)  
    //         .ToArray()
    //     );
    // }

    // private static char[] ConvertToDashedWord(string originalWord)
    // {
    //     char[] dashedWord = new char[originalWord.Length];

    //     for (int i = 0; i < originalWord.Length; i++)
    //     {
    //         dashedWord[i] = originalWord[i] switch
    //         {
    //             '-' => '-',
    //             ' ' => ' ',
    //             _ => '_'
    //         };
    //     }

    //     return dashedWord;
    // }
}
