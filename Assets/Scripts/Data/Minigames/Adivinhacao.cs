using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Adivinhacao", menuName = "ScriptableObjects/Minigames/Adivinhacao")]
public class Adivinhacao : ScriptableObject
{
    [Header("Settings")]
    public LivingBeings livingBeings;
    public int numberOfAlternatives = 8;


    [Space(5)]
    [Header("Generated Game")]
    public LivingBeing question;
    public int answerIndex;
    public List<LivingBeing> alternatives;
    public bool usingAnimals;

    [ContextMenu("Generate Game")]
    public void GenerateGame()
    {
        usingAnimals = Random.Range(0, 2) == 1;
        alternatives.Clear();

        if (usingAnimals) 
        {
            List<Animal> selectedAnimals = livingBeings.GetListOfRandomAnimals(numberOfAlternatives);
            foreach (Animal animal in selectedAnimals)
                alternatives.Add(animal as LivingBeing);
        }
        else 
        {
            List<Plant> selectedPlants = livingBeings.GetListOfRandomPlants(numberOfAlternatives);
            foreach (Plant plant in selectedPlants)
                alternatives.Add(plant as LivingBeing);
        }

        answerIndex = Random.Range(0, alternatives.Count);
        question = alternatives[answerIndex];
    }
}
