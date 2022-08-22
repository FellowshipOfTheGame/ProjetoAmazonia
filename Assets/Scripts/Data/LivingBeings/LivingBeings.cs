using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[CreateAssetMenu(fileName = "SeresVivos", menuName = "ScriptableObjects/SeresVivos")]
public class LivingBeings : ScriptableObject
{
    [Header("Data")]
    public List<Animal> animals;
    public List<Plant> plants;

#if UNITY_EDITOR
    [Space(5)]
    [Header("Reference Finder Tool Settings")]
    public string livingBeingsDataFolderPath = "Assets/ScriptableObjects/LivingBeings";
#endif

    public LivingBeing GetRandomLivingBeing()
    {
        int rand = Random.Range(0, animals.Count + plants.Count);
        return rand < animals.Count ? animals[rand] as LivingBeing : plants[rand - animals.Count] as LivingBeing;
    }

    public Animal GetRandomAnimal()
    {
        return animals[Random.Range(0, animals.Count)];
    }

    public List<Animal> GetListOfRandomAnimals(int quantity)
    {
        List<Animal> randomAnimals = new List<Animal>();
        HashSet<int> indices = new HashSet<int>();

        while (randomAnimals.Count < quantity)
        {
            int rand = Random.Range(0, animals.Count);
            if (indices.Contains(rand))
                continue;

            indices.Add(rand);
            randomAnimals.Add(animals[rand]);
        }

        return randomAnimals;
    }

    public Plant GetRandomPlant()
    {
        return plants[Random.Range(0, plants.Count)];
    }

    public List<Plant> GetListOfRandomPlants(int quantity)
    {
        List<Plant> randomPlants = new List<Plant>();
        HashSet<int> indices = new HashSet<int>();

        while (randomPlants.Count < quantity)
        {
            int rand = Random.Range(0, plants.Count);
            if (indices.Contains(rand))
                continue;

            indices.Add(rand);
            randomPlants.Add(plants[rand]);
        }

        return randomPlants;
    }

#if UNITY_EDITOR
    [ContextMenu("Find All References")]
    public void FindAllReferences()
    {
        animals = new List<Animal>();
        plants = new List<Plant>();
        
        string[] livingBeingFolders = Directory.GetDirectories(livingBeingsDataFolderPath);
        foreach (var folder in livingBeingFolders)
        {
            string[] livingBeingFiles = Directory.GetFiles(folder, "*.asset"); 
            foreach (var file in livingBeingFiles)
            {
                var livingBeing = (LivingBeing)AssetDatabase.LoadAssetAtPath(file, typeof(LivingBeing));
                if (livingBeing)
                {
                    Animal animal;
                    Plant plant;

                    if (animal = livingBeing as Animal)
                        animals.Add(animal);
                    else if (plant = livingBeing as Plant)
                        plants.Add(plant);
                }
            }
        }
    }
#endif
}
