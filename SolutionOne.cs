using OpenCover.Framework.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SolutionOne : MonoBehaviour
{
    [SerializeField] string characterName, characterClass, race;
    [SerializeField] int level, conScore;
    [SerializeField] bool tough, stout, averageRolls;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(characterName + "'s HP is " + CalculateHP());
    }

    int RollDie(int type)
    {
        return UnityEngine.Random.Range(1, type);
    }

    int CalculateHP()
    {
        int HP;
        int hitDie;
        int conModifier = (conScore / 2) - 5;

        switch (characterClass.ToLower()) // Calculate hit die based on class
        {
            case "sorcerer":
            case "wizard":
                hitDie = 6;
                break;

            case "fighter":
            case "ranger":
            case "paladin":
                hitDie = 10;
                break;

            case "barbarian":
                hitDie = 12;
                break;

            default:
                hitDie = 8;
                break;
        }

        if (averageRolls) // Calculate result of average rolls based on hit die and level
            HP = Mathf.CeilToInt((0.5f * hitDie + conModifier) * level);
        else
        {
            HP = 0;
            for (int i = 0; i < level; i++) // Roll a die for each level and add it to HP
                HP += RollDie(hitDie) + conModifier;
        }

        if (tough) // Add HP from Tough feat
            HP += 2 * level;

        if (stout) // Add HP from Stout feat
            HP += level;

        if (race.ToLower() == "dwarf") // Add HP from Dwarf race
            HP += 2 * level;

        if (race.ToLower() == "orc" || race.ToLower() == "goliath") // Add HP from Orc or Goliath race
            HP += 2 * level;

        return HP;
    }
}
