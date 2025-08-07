
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DataModels;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    public Monster CurrentMonster { get; private set; }
    public Dungeon CurrentDungeon { get; private set; }

    [SerializeField] private QuestionUI questionUI;

    private int currentMonsterIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void StartBattle(Dungeon dungeon)
    {
        CurrentDungeon = dungeon;
        currentMonsterIndex = 0;
        PresentNextMonster();
    }

    private void PresentNextMonster()
    {
        if (currentMonsterIndex < CurrentDungeon.Monsters.Count)
        {
            CurrentMonster = CurrentDungeon.Monsters[currentMonsterIndex];
            questionUI.DisplayQuestion(CurrentMonster.WordData.EnglishWord, GetChoices(), OnChoiceSelected);
        }
        else
        {
            Debug.Log("Dungeon Cleared!");
            // Handle dungeon clear logic (e.g., show clear screen, unlock next dungeon)
        }
    }

    private List<string> GetChoices()
    {
        List<string> choices = new List<string>(CurrentMonster.IncorrectChoices);
        choices.Add(CurrentMonster.WordData.JapaneseTranslation);
        return choices.OrderBy(a => Random.value).ToList(); // Shuffle choices
    }

    private void OnChoiceSelected(string selectedChoice)
    {
        if (selectedChoice == CurrentMonster.WordData.JapaneseTranslation)
        {
            Debug.Log("Correct!");
            // Apply damage to monster, play animation
            CurrentMonster.HP -= 1; // Dummy damage
            if (CurrentMonster.HP <= 0)
            {
                Debug.Log("Monster defeated!");
                currentMonsterIndex++;
                PresentNextMonster();
            }
        }
        else
        {
            Debug.Log("Incorrect!");
            // Monster attacks hero, record for review system
        }
    }
}
