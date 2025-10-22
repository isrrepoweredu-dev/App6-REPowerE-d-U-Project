using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using TMPro;
using Image = UnityEngine.UI.Image;

public class chatcontroll : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public UnityEngine.UI.Button nextButton;
    public TextMeshProUGUI nextButtonText;
    public GameObject imagePanel;
    public Image imageOnPanel;

    [Header("Highlighting")]
    public Material highlightMaterial;
    public Material normalHeatpumpMaterial;
    public Material normalACUnitMaterial;
    public Material normalTubesMaterial;

    public Material normalOut1;
    public Material normalOut2;
    public Material normalOut3;
    public Material normalGrille1;
    public Material normalGrille2;
    public Material normalGrille3;
    public Material normalGrille4;
    public Material normalFan;
    public Material normalMotorFan;
    public Material normalHeats;
    public Material normalCompressor;
    public Material normalCapacitor;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues;

    [Header("Images to display")]
    public Image[] imagesToDisplay;
    public GameObject panelimages;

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
        //if (index == 2)
        //{
        //    HighlightHeatpump("heatpump"); // highlight before the typing begins
        //    panelimages.SetActive(true);  // Make the toggler object active
        //    if (imagesToDisplay.Length > 0)
        //    {
        //        imagesToDisplay[0].gameObject.SetActive(true);  // Show the first image
        //    }
        //}

        if(index == 4)
        {
            HighlightHeatpump("out1");
            HighlightHeatpump("out2");
            HighlightHeatpump("out3");
        }

        if (index == 6)
        {
            //get protection OUT 
            HighlightHeatpump("grille1");
            HighlightHeatpump("grille2");
            HighlightHeatpump("grille3");
            HighlightHeatpump("grille4");

        }

        if (index == 8)
        {
            UnlightHeatpump("grille1", normalGrille1);
            UnlightHeatpump("grille2", normalGrille2);
            UnlightHeatpump("grille3", normalGrille3);
            UnlightHeatpump("grille4", normalGrille4);
            HighlightHeatpump("fan1");
            HighlightHeatpump("fan2");
            HighlightHeatpump("fan3");
            HighlightHeatpump("fan4");


        }

        if (index == 10)
        {
            UnlightHeatpump("fan1", normalFan);
            UnlightHeatpump("fan2", normalFan);
            UnlightHeatpump("fan3", normalFan);
            UnlightHeatpump("fan4", normalFan);
            HighlightHeatpump("fanmotor1");
            HighlightHeatpump("fanmotor2");
            HighlightHeatpump("fanmotor3");

        }

        if (index == 12)
        {
            UnlightHeatpump("fanmotor1", normalMotorFan);
            UnlightHeatpump("fanmotor2", normalMotorFan);
            UnlightHeatpump("fanmotor3", normalMotorFan);
            HighlightHeatpump("heats");

        }

        if (index == 14)
        {
            UnlightHeatpump("heats", normalHeats);
            HighlightHeatpump("crompessor1");
            HighlightHeatpump("crompessor2");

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
        GameObject[] heatpumps = GameObject.FindGameObjectsWithTag(tag);

        if (heatpumps.Length == 0)
        {
            Debug.LogWarning("No objects with tag '" + tag + "' found in the scene.");
            return;
        }

        foreach (GameObject heatpump in heatpumps)
        {
            Renderer renderer = heatpump.GetComponent<Renderer>();
            if (renderer == null)
            {
                Debug.LogWarning("Heatpump object '" + heatpump.name + "' does not have a Renderer component.");
                continue;
            }

            if (highlightMaterial != null)
            {
                renderer.material = highlightMaterial;
                Debug.Log("Applied highlight material to " + heatpump.name);
            }
            else
            {
                Debug.LogWarning("Highlight material not assigned in inspector.");
                break;
            }
        }
    }

    private void UnlightHeatpump(string tag, Material materialt)
    {
        GameObject[] heatpumps = GameObject.FindGameObjectsWithTag(tag);

        if (heatpumps.Length == 0)
        {
            Debug.LogWarning("No objects with tag '" + tag + "' found in the scene.");
            return;
        }

        foreach (GameObject heatpump in heatpumps)
        {
            Renderer renderer = heatpump.GetComponent<Renderer>();
            if (renderer == null)
            {
                Debug.LogWarning("Heatpump object '" + heatpump.name + "' does not have a Renderer component.");
                continue;
            }

            if (materialt != null)
            {
                renderer.material = materialt;
                Debug.Log("Reverted material on " + heatpump.name);
            }
            else
            {
                Debug.LogWarning("Provided material for unlighting is null.");
                break;
            }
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
               
                break;
            case 4:
                //light acunit
                break;
            case 5:
               
                break;
            case 6:
                //light tubes
                break;
            case 7:
              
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


