using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MemoriaMinigame", menuName = "ScriptableObjects/Minigames/MemoriaMinigame")]
public class MemoriaMinigame : ScriptableObject
{
    [Header("Settings")]
    [SerializeField] LivingBeings livingBeings;
    public GameObject card;
    public Sprite cardBack;
    public int pairs = 10;
    public float timeToFlipCorrectCards = 0.5f;
    public float timeToFlipWrongCards = 1.5f;
    public int stepsToAdvance = 2;
    [TextArea][SerializeField] string winMessage = "Parabéns, jogador {0}, você venceu!! Avance {1} casas.";
    [TextArea][SerializeField] string moreThanOneWinnerMessage = "Parabéns, jogadores {0}, vocês venceram!! Avancem {1} casas.";

    [Space(5)]
    [Header("Generated Game")]
    public List<Animal> animals;
    public Dictionary<int, int> scoreboard;

#if UNITY_EDITOR
    [ContextMenu("Generate Game")]
    private void GenerateGame()
    {
        GenerateGame(3);
    }
#endif 

    public void GenerateGame(int players)
    {
        animals = livingBeings.GetListOfRandomAnimals(pairs);

        scoreboard = new Dictionary<int, int>();
        for (int i = 0; i < players; i++)
            scoreboard.Add(i, 0);
    }

    public void AddPoint(int player)
    {
        scoreboard[player]++;
    }

    public List<int> GetWinners()
    {
        List<int> winners = new List<int>();
        int maxScore = 0;

        foreach (var score in scoreboard.Values)
            maxScore = Mathf.Max(maxScore, score);

        foreach (var playerScore in scoreboard)
        {
            Debug.Log($"Player score{playerScore}");
            if (playerScore.Value == maxScore)
                winners.Add(playerScore.Key);
        }

        return winners;
    }

    public string GetWinMessage()
    {
        List<int> winners = GetWinners();
        
        string winnersText;
        if (winners.Count == 1)
        {
            winnersText = $"jogador {(winners[0] + 1).ToString()}";
            return String.Format(winMessage, winnersText, stepsToAdvance.ToString());
        }
        else 
        {
            winnersText = "jogadores ";
            for (int i = 0; i < winners.Count; i++)
            {
                if (i == 0)
                    winnersText += (winners[i] + 1).ToString();
                else if (i + 1 != winners.Count)
                    winnersText += ", " + (winners[i] + 1).ToString();
                else
                    winnersText += " e " + (winners[i] + 1).ToString();
            }

            return String.Format(moreThanOneWinnerMessage, winnersText, stepsToAdvance.ToString());
        }
    }
}