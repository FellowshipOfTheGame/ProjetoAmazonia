using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SeresVivos", menuName = "ScriptableObjects/SeresVivos")]
public class SeresVivos : ScriptableObject
{
    public List<Animal> animais;
    public List<Planta> plantas;

    public Animal GetRandomAnimal()
    {
        return animais[Random.Range(0, animais.Count - 1)];
    }

    public List<Animal> GetListOfRandomAnimals(int quantity)
    {
        List<Animal> randomAnimals = new List<Animal>();
        HashSet<int> indices = new HashSet<int>();

        while (randomAnimals.Count < quantity)
        {
            int rand = Random.Range(0, animais.Count - 1);
            if (indices.Contains(rand))
                continue;

            indices.Add(rand);
            randomAnimals.Add(animais[rand]);
        }

        return randomAnimals;
    }

    public Planta GetRandomPlant()
    {
        return plantas[Random.Range(0, plantas.Count - 1)];
    }

    public List<Planta> GetListOfRandomPlants(int quantity)
    {
        List<Planta> randomPlants = new List<Planta>();
        HashSet<int> indices = new HashSet<int>();

        while (randomPlants.Count < quantity)
        {
            int rand = Random.Range(0, plantas.Count - 1);
            if (indices.Contains(rand))
                continue;

            indices.Add(rand);
            randomPlants.Add(plantas[rand]);
        }

        return randomPlants;
    }
}

