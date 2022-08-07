using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System.Globalization;

[CreateAssetMenu(fileName = "ForcaMinigame", menuName = "ScriptableObjects/Minigames/ForcaMinigame")]
public class ForcaMinigame : ScriptableObject	
{
    [SerializeField] LivingBeings livingBeings;
    public Animal animal;
    public string capitalizedWord;

    // TODO: Initialize those variables and use here?
    public string wordInASCII;
    public char[] dashedWord;

    [ContextMenu("Generate Game")]
    public void GenerateGame()
    {
        animal = livingBeings.GetRandomAnimal();
        capitalizedWord = animal.name.ToUpper();
    }

    private static string ConvertToASCII(string originalWord)
    {
        return new string(
            originalWord  
            .Normalize(NormalizationForm.FormD)  
            .Where(ch => char.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)  
            .ToArray()
        );
    }

    private static char[] ConvertToDashedWord(string originalWord)
    {
        char[] dashedWord = new char[originalWord.Length];

        for (int i = 0; i < originalWord.Length; i++)
        {
            dashedWord[i] = originalWord[i] switch
            {
                '-' => '-',
                ' ' => ' ',
                _ => '_'
            };
        }

        return dashedWord;
    }
}
