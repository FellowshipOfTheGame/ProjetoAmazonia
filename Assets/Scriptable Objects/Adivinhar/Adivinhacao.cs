using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Adivinhacao", menuName = "ScriptableObjects/Adivinhacao")]
public class Adivinahcao : ScriptableObject
{
    [Header("Configuração")]
    public SeresVivos seresVivos;
    public int numberOfAlternatives = 8;


    [Space(5)]
    [Header("Jogo gerado")]
    public SerVivo question;
    public List<SerVivo> alternatives;
    public bool usingAnimals;

    public void GenerateGame()
    {
        usingAnimals = Random.Range(0, 1) == 1;
        alternatives.Clear();

        if (usingAnimals) 
        {
            List<Animal> selectedAnimals = seresVivos.GetListOfRandomAnimals(numberOfAlternatives + 1);
            question = selectedAnimals[0];

            for (int i = 1; i < selectedAnimals.Count; i++) 
            {
                alternatives.Add(selectedAnimals[i]);
            }
        }
        else 
        {
            List<Planta> selectedPlants = seresVivos.GetListOfRandomPlants(numberOfAlternatives + 1);
            question = selectedPlants[0];

            for (int i = 1; i < selectedPlants.Count; i++) 
            {
                alternatives.Add(selectedPlants[i]);
            }
        }
    }
}
