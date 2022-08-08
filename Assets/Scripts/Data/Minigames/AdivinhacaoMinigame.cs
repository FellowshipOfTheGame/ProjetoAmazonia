using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AdivinhacaoMinigame", menuName = "ScriptableObjects/Minigames/AdivinhacaoMinigame")]
public class AdivinhacaoMinigame : ScriptableObject
{
    [Header("Settings")]
    [SerializeField] LivingBeings livingBeings;
    public int numberOfAlternatives = 8;
    public int stepsToAdvance = 2;
    public float[] zoomSteps;
    private int currentZoomStep;
    private string winMessage = "Parabéns, jogador {0}, você acertou! Esta é a foto de {1}!! Avance {2} casas.";
    private string loseMessage = "Que pena, você errou! Esta é a foto de {0}. Mais sorte da próxima vez!";


    [Space(5)]
    [Header("Generated Game")]
    public LivingBeing question;
    public int answerIndex;
    public List<LivingBeing> alternatives;
    public bool usingAnimals;

    public void GenerateGame()
    {
        usingAnimals = UnityEngine.Random.Range(0, 2) == 1;
        alternatives.Clear();
        currentZoomStep = 0;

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

        answerIndex = UnityEngine.Random.Range(0, alternatives.Count);
        question = alternatives[answerIndex];
    }

    
    public string GetWinMessage(int playerNumber)
    {
        return String.Format(winMessage, playerNumber.ToString(), question.name, stepsToAdvance.ToString());
    }

    public string GetLoseMessage()
    {
        return String.Format(loseMessage, question.name);
    }

    public float GetNextZoomStep()
    {
        Debug.Log(zoomSteps[currentZoomStep]);
        if (currentZoomStep >= zoomSteps.Length)
            return 1;
        return zoomSteps[currentZoomStep++];
    }
}


