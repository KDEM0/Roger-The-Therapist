using UnityEngine;
using TMPro;

public class TextBehaviour : MonoBehaviour
{
    public int points;
    public TMP_Text bullyText;
    public TMP_Text responseText;
    public TMP_Text newText1;    // Add this new TMP_Text reference
    public TMP_Text newText2;    // Add this new TMP_Text reference
    float textSkipCooldown = 0;
    float textSkipRate = 3f;
    public string[] pathADialogue;
    public string[] pathBDialogue;
    public string[] pathAResponses;
    public string[] pathBResponses;
    public string[] confirmationResponsesA;
    public string[] confirmationResponsesB;
    public string[] newText1Dialogue; // Add this new array for the new text content
    public string[] newText2Dialogue; // Add this new array for the new text content
    public int currentLineIndex = 0;
    private int selectedButton = 0;
    private bool hasChosen = false;
    private string[] currentDialogue;
    private string[] currentResponses;
    private bool hasResponded = false;

    void Start()
    {
        points = 0;
        currentLineIndex = 0;

        if (pathADialogue != null && pathADialogue.Length > 0)
        {
            currentDialogue = pathADialogue;
            bullyText.text = currentDialogue[currentLineIndex];
        }

        currentResponses = pathAResponses; // Default to path A responses
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentDialogue != null && currentLineIndex < currentDialogue.Length - 1)
            {
                currentLineIndex++;
                bullyText.text = currentDialogue[currentLineIndex];
            }
        }
    }

    public void ButtonA() 
    {
        selectedButton = 1;
    }

    public void ButtonB() 
    {
        selectedButton = 2;
    }

    public void ShowCurrentResponse()
    {
        currentResponses = (currentDialogue == pathADialogue) ? pathAResponses : pathBResponses;
        if (currentResponses != null && currentResponses.Length > currentLineIndex)
        {
            responseText.text = currentResponses[currentLineIndex];
        }
    }

    public void ConfirmButton()
    {
        // keybinds
        if (selectedButton == 0) 
        {
            return;
        }

        if (selectedButton == 1)
        {
            currentDialogue = pathADialogue;
            if (currentLineIndex < currentDialogue.Length - 1)
            {
                currentLineIndex++;
                bullyText.text = currentDialogue[currentLineIndex];
                responseText.text = confirmationResponsesA[currentLineIndex];
                
                // Update the new text elements
                if (currentLineIndex < newText1Dialogue.Length)
                    newText1.text = newText1Dialogue[currentLineIndex];
                if (currentLineIndex < newText2Dialogue.Length)
                    newText2.text = newText2Dialogue[currentLineIndex];
            }
            else
            {
                bullyText.text = "Einde dialoog A.";
            }
        }
        // confirm (niet zeker)
        else if (selectedButton == 2)
        {
            currentDialogue = pathBDialogue;
            if (currentLineIndex < currentDialogue.Length - 1)
            {
                currentLineIndex++;
                bullyText.text = currentDialogue[currentLineIndex];
                responseText.text = confirmationResponsesB[currentLineIndex];
                points++;
                
                // Update the new text elements
                if (currentLineIndex < newText1Dialogue.Length)
                    newText1.text = newText1Dialogue[currentLineIndex];
                if (currentLineIndex < newText2Dialogue.Length)
                    newText2.text = newText2Dialogue[currentLineIndex];
            }
            else
            {
                bullyText.text = "Einde dialoog B.";
            }
        }
        selectedButton = 0;
    }
}
