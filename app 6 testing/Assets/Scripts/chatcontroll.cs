using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class chatcontroll : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;
    public TextMeshProUGUI nextButtonText;
    public GameObject imagePanel;
    public Image imageOnPanel;

    [Header("Highlighting")]
    public Material highlightMaterial;
    public Material normalHeatpumpMaterial;
    public Material normalACUnitMaterial;
    public Material normalTubesMaterial;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues;

    [Header("Images to display")]
    public Image[] imagesToDisplay;

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextDialogue);
        }

        // Start with the first dialogue
        StartDialogue();
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        // Disable next button while typing
        if (nextButton != null)
        {
            nextButton.interactable = false;
        }

        // ✅ Trigger side-effects immediately when a dialogue starts
        if (index == 2)
        {
            HighlightHeatpump("heatpump"); // highlight before the typing begins
        }

        if (index == 4)
        {
            HighlightHeatpump("acunit"); // highlight before the typing begins
        }

        if(index == 6)
        {
            HighlightHeatpump("tubes");
        }

        if(index == 10)
        {
            HighlightHeatpump("heatpump");
            HighlightHeatpump("acunit");
        }


        // Start the typewriter effect
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        // Parse rich text tags properly
        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text.ToCharArray())
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        // Enable next button after typing is complete
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        // If still typing, complete the text immediately
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        // Check if we've reached the end of dialogues
        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        // Show the next dialogue
        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        // Enable next button
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    private void HighlightHeatpump(string tag)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (highlightMaterial != null)
        {
            renderer.material = highlightMaterial;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }

    private void UnlightHeatpump(string tag, Material materialt)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (highlightMaterial != null)
        {
            renderer.material = materialt;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }



  
    // Override this method to add functionality when a dialogue is displayed
    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        switch (dialogueIndex)
        {
            case 0:
                Debug.Log("Dialogue 1 displayed");
                break;

            case 1:
                Debug.Log("Dialogue 2 displayed");
                break;

            case 2:
                Debug.Log("Dialogue 3 displayed");
                // (Highlight already triggered in ShowDialogue)
                break;

            case 3:
                Debug.Log("Dialogue 4 displayed");
                UnlightHeatpump("heatpump", normalHeatpumpMaterial);
                break;
            case 4:
                //light acunit
                break;
            case 5:
                UnlightHeatpump("acunit", normalACUnitMaterial);
                break;
            case 6:
                //light tubes
                break;
            case 7:
                UnlightHeatpump("tubes", normalTubesMaterial);
                break;


        }
    }

    // Override this method to add functionality when the dialogue ends
    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended");
        // Add any final functionality here
    }

    // Optional: Skip dialogue with keyboard
    void Update()
    {
        // Allow skipping with spacebar or enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            NextDialogue();
        }
    }
}


