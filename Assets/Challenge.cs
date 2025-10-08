using UnityEngine;
using System;
using EasyButtons;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor.UI;

public class Challenge : MonoBehaviour
{
    public int Seed;
    public System.Random Seeder;
    public System.Random Rng;
    
    [Header("Vibes")]
    public int NumMovementGoals = 8;
    public float MovementGoalSize = 10;

    public float MinGoalElevation = 0;
    public float MaxGoalElevation = 50;


    [Header("Controls")]
    public KeyCode ResetKey = KeyCode.R;
    public KeyCode ChangeSeedKey = KeyCode.T;


    [Header("Boring")]
    public Terrain LevelTerrain;
    public GameObject GoalContainer;
    public GameObject MovementGoalPrefab;
    public Collider PlayerCollider;

    void Start()
    {
        Seeder = new();
        GenerateSeed();
        Reset();
    }

    [Button]
    public void GenerateSeed()
    {
        Seed = Seeder.Next();
    }

    public static Vector3 GetRandomPointOnTerrain(Terrain terrain, System.Random rng)
    {
        Vector3 boundingBoxMin = terrain.GetPosition();
        Vector3 boundingBoxSize = terrain.terrainData.size;

        Vector3 samplePoint = new(
            boundingBoxMin.x + (float)rng.NextDouble() * boundingBoxSize.x,
            0,
            boundingBoxMin.z + (float)rng.NextDouble() * boundingBoxSize.z);

        float height = terrain.SampleHeight(samplePoint);

        return new Vector3(
            samplePoint.x,
            boundingBoxMin.y + height,
            samplePoint.z
        );
    }

    [Button]
    public void UseSeed(int seed)
    {
        Seed = seed;
        Reset();
    }

    [Button]
    public void Reset()
    {
        Rng = new System.Random(Seed);

        foreach (Transform goal in GoalContainer.transform)
        {
            Destroy(goal.gameObject);
        }

        for (int i = 0; i < NumMovementGoals; i++)
        {
            float elevation = MinGoalElevation + (float)Rng.NextDouble() * MaxGoalElevation;
            Vector3 position = GetRandomPointOnTerrain(LevelTerrain, Rng) + Vector3.up * elevation;

            GameObject movementGoal = Instantiate(MovementGoalPrefab, position, Quaternion.identity, GoalContainer.transform);
            movementGoal.transform.localScale = Vector3.one * MovementGoalSize;
            movementGoal.GetComponent<MovementGoal>().PlayerCollider = PlayerCollider;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(ChangeSeedKey))
        {
            GenerateSeed();
            Reset();
        }

        if (Input.GetKeyDown(ResetKey))
        {
            Reset();
        }
    }
}
