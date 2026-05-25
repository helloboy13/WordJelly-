using System.Collections.Generic;
using System.Linq; // Required for SequenceEqual
using UnityEngine;

public class WordleLogic : MonoBehaviour
{
    // Using List instead of HashSet to track the EXACT order of touches
    private List<int> word = new List<int>();

    public StartManagement startManagement;
    public bool IsDragging;

    [Header("Word 1 (CUP)")]
    public GameObject C_Empty; public GameObject C_Word;
    public GameObject U_Empty; public GameObject U_Word;
    public GameObject P_Empty; public GameObject P_Word;
    public bool word1Complete = false;

    [Header("Word 2 (UP)")]
    public GameObject u_Empty; public GameObject u_Word;
    public GameObject p_Empty; public GameObject p_Word;
    public bool word2Complete = false;

    public void StartWord()
    {
        word.Clear();
        IsDragging = true;
    }

    public void AddLetter(int id)
    {
        // PROTECTION: Only add if the letter hasn't been touched in this swipe yet
        // This mimics HashSet's uniqueness but keeps the List's order
        if (!word.Contains(id))
        {
            word.Add(id);
            Debug.Log("Added letter: " + id);
        }
    }

    public void EndWord()
    {
        IsDragging = false;

        // Define the correct sequences (The order matters here!)
        int[] requiredCUP = { 1, 2, 3 }; // C=1, U=2, P=3
        int[] requiredUP = { 2, 3 };    // U=2, P=3

        // Check for CUP
        if (word.SequenceEqual(requiredCUP))
        {
            SetWord1State(true);
            word1Complete = true;
        }
        // Check for UP
        else if (word.SequenceEqual(requiredUP))
        {
            SetWord2State(true);
            word2Complete = true;
        }

        // Always clear the current attempt so the next swipe starts fresh
        word.Clear();
    }

    private void Update()
    {
        // Check if both words are found
        if (word1Complete && word2Complete)
        {
            startManagement.declareWin();

            // We reset so the player can play again or to clear the board
            reset();
        }
    }

    // Helper methods to keep the logic clean and avoid repetitive code
    private void SetWord1State(bool isFound)
    {
        C_Empty.SetActive(!isFound);
        U_Empty.SetActive(!isFound);
        P_Empty.SetActive(!isFound);

        C_Word.SetActive(isFound);
        U_Word.SetActive(isFound);
        P_Word.SetActive(isFound);
    }

    private void SetWord2State(bool isFound)
    {
        u_Empty.SetActive(!isFound);
        p_Empty.SetActive(!isFound);

        u_Word.SetActive(isFound);
        p_Word.SetActive(isFound);
    }

    public void reset()
    {
        SetWord1State(false);
        SetWord2State(false);
        word1Complete = false;
        word2Complete = false;
        word.Clear();
    }
}