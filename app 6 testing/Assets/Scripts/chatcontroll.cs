using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class chatcontroll : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public UnityEngine.UI.Button nextButton;
    public TextMeshProUGUI nextButtonText;
    public TextMeshProUGUI housemanipulation;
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
    public Material acwhite;
    public Material acdoor;
    public Material acfilters;
    public float speed = 0.1f;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f;

    [Tooltip("How far each part should rise")]
    public float riseHeight = 0.5f;

    [Tooltip("How fast the parts should move upwards")]
    public float riseSpeed = 1.0f;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues_EN;

    [TextArea(3, 10)]
    public string[] dialogues_PT;

    [TextArea(3, 10)]
    public string[] dialogues_ES;

    [TextArea(3, 10)]
    public string[] dialogues_DE;

    [TextArea(3, 10)]
    public string[] dialogues_SK;

    [TextArea(3, 10)]
    public string[] dialogues;

    [Header("Images to display")]
    public Image[] imagesToDisplay;
    public GameObject panelimages;

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private GameObject outpart1;
    private GameObject outpart2;
    private GameObject outpart3;
    private GameObject outpart4;
    private GameObject outpart5;
    private GameObject outpart6;
    private GameObject outpart7;
    private GameObject outpart8;
    private GameObject outpart9;
    private GameObject acunit;
    private GameObject acdoor1;
    private GameObject acdoor2;
    private GameObject acdown1;
    private GameObject acdown2;
    private GameObject z1;
    private GameObject z2;
    private GameObject z3;
    private GameObject heati;

    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            switch (LanguageSwap.Current)
            {
                case "PT": nextButtonText.text = "Seguinte"; break;
                case "ES": nextButtonText.text = "Siguiente"; break;
                case "DE": nextButtonText.text = "Weiter"; break;
                case "SK": nextButtonText.text = "Ďalej"; break;
                default: nextButtonText.text = "Next"; break;
            }
            nextButton.onClick.AddListener(NextDialogue);
        }

        switch (LanguageSwap.Current)
        {
            case "PT": housemanipulation.text = "Manipulação da Casa"; break;
            case "ES": housemanipulation.text = "Alternar manipulación del modelo"; break;
            case "DE": housemanipulation.text = "Steuerung umschalten"; break;
            case "SK": housemanipulation.text = "Manipulácia s modelom"; break;
            default: housemanipulation.text = "Model Manipulation Toggle"; break;
        }

        // Start with the first dialogue
        ApplyLanguage();
        StartDialogue();
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void ApplyLanguage()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": dialogues = dialogues_PT; break;
            case "ES": dialogues = dialogues_ES; break;
            case "DE": dialogues = dialogues_DE; break;
            case "SK": dialogues = dialogues_SK; break;
            default: dialogues = dialogues_EN; break;
        }
    }

    private void FindSeasonObjectsInHierarchy(GameObject parent)
    {
        // Search through all children (even inactive ones)
        foreach (Transform child in parent.transform)
        {
            if (child.CompareTag("out2"))
            {
                outpart1 = child.gameObject;
            }
            if (child.CompareTag("grille1"))
            {
                outpart2 = child.gameObject;
            }
            if (child.CompareTag("grille2"))
            {
                outpart3 = child.gameObject;
            }
            if (child.CompareTag("grille3"))
            {
                outpart4 = child.gameObject;
            }
            if (child.CompareTag("grille4"))
            {
                outpart5 = child.gameObject;
            }
            if (child.CompareTag("s1"))
            {
                outpart6 = child.gameObject;
            }
            if (child.CompareTag("s2"))
            {
                outpart7 = child.gameObject;
            }
            if (child.CompareTag("s3"))
            {
                outpart8 = child.gameObject;
            }
            if (child.CompareTag("s4"))
            {
                outpart9 = child.gameObject;
            }
            if (child.CompareTag("acunit"))
            {
                acunit = child.gameObject;
            }
            if (child.CompareTag("doorac"))
            {
                acdoor2 = child.gameObject;
            }
            if (child.CompareTag("remove"))
            {
                acdoor1 = child.gameObject;
            }
            if (child.CompareTag("lowerac"))
            {
                acdown2 = child.gameObject;
            }
            if (child.CompareTag("remove2"))
            {
                acdown1 = child.gameObject;
            }
            if (child.CompareTag("z1"))
            {
                z1 = child.gameObject;
            }
            if (child.CompareTag("z2"))
            {
                z2 = child.gameObject;
            }
            if (child.CompareTag("z3"))
            {
                z3 = child.gameObject;
            }
            if (child.CompareTag("h3"))
            {
                heati = child.gameObject;
            }
            // Recursively search deeper children
            if (child.childCount > 0)
            {
                FindSeasonObjectsInHierarchy(child.gameObject);
            }
        }
    }

    private IEnumerator RiseAndDeactivate(GameObject obj)
    {
        Vector3 startPos = obj.transform.position;
        //Vector3 targetPos = startPos + Vector3.up * riseHeight;
        Vector3 targetPos = startPos + Vector3.back * riseHeight;

        float elapsed = 0f;
        while (elapsed < riseHeight / riseSpeed)
        {
            obj.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / (riseHeight / riseSpeed));
            elapsed += Time.deltaTime;
            yield return null;
        }

        obj.transform.position = targetPos;
        yield return new WaitForSeconds(0.5f);
        obj.SetActive(false);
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
            //UNCOMMENT LATER
            //nextButton.interactable = false;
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
            panelimages.SetActive(true);  
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[0].gameObject.SetActive(true);  // Show the first image
            }
        }

        if (index == 6)
        {
            UnlightHeatpump("out1", normalOut1);
            UnlightHeatpump("out3", normalOut3);
            UnlightHeatpump("out2", normalOut2);

            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag
            FindSeasonObjectsInHierarchy(arObject);

            StartCoroutine(RiseAndDeactivate(outpart1));
            StartCoroutine(RiseAndDeactivate(outpart6));
            StartCoroutine(RiseAndDeactivate(outpart7));
            StartCoroutine(RiseAndDeactivate(outpart8));
            StartCoroutine(RiseAndDeactivate(outpart9));


            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[1].gameObject.SetActive(true);  // Show the first image
            }

            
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

            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag
            FindSeasonObjectsInHierarchy(arObject);
            StartCoroutine(RiseAndDeactivate(outpart2));
            StartCoroutine(RiseAndDeactivate(outpart3));
            StartCoroutine(RiseAndDeactivate(outpart4));
            StartCoroutine(RiseAndDeactivate(outpart5));

            HighlightHeatpump("fan1");
            HighlightHeatpump("fan2");
            HighlightHeatpump("fan3");
            HighlightHeatpump("fan4");
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[2].gameObject.SetActive(true);  // Show the first image
            }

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
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[3].gameObject.SetActive(true);  // Show the first image
            }

        }

        if (index == 12)
        {
            UnlightHeatpump("fanmotor1", normalMotorFan);
            UnlightHeatpump("fanmotor2", normalMotorFan);
            UnlightHeatpump("fanmotor3", normalMotorFan);
            HighlightHeatpump("heats");
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[4].gameObject.SetActive(true);  // Show the first image
            }

        }

        if (index == 14)
        {
            UnlightHeatpump("heats", normalHeats);
            HighlightHeatpump("c1");
            HighlightHeatpump("c2");
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[5].gameObject.SetActive(true);  // Show the first image
            }

        }

        if (index == 16)
        {
            UnlightHeatpump("c1", normalCompressor);
            UnlightHeatpump("c2", normalCompressor);
            HighlightHeatpump("capacitor");
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[6].gameObject.SetActive(true);  // Show the first image
            }

        }

        if (index == 18)
        {
            UnlightHeatpump("capacitor", normalCapacitor);
            HighlightHeatpump("insidetubes");

            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[7].gameObject.SetActive(true);  // Show the first image
            }

        }
        
        if (index == 20)
        {
            HighlightHeatpump("outsidetubes");

            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[8].gameObject.SetActive(true);  // Show the first image
            }

        }

        if (index == 22)
        {
            imagesToDisplay[0].gameObject.SetActive(false);
            imagesToDisplay[1].gameObject.SetActive(false);
            imagesToDisplay[2].gameObject.SetActive(false);
            imagesToDisplay[3].gameObject.SetActive(false);
            imagesToDisplay[4].gameObject.SetActive(false);
            imagesToDisplay[5].gameObject.SetActive(false);
            imagesToDisplay[6].gameObject.SetActive(false);
            imagesToDisplay[7].gameObject.SetActive(false);
            imagesToDisplay[8].gameObject.SetActive(false);
            panelimages.SetActive(false);
            GameObject arObject = GameObject.FindGameObjectWithTag("heatpump");
            GameObject arObject2 = GameObject.FindGameObjectWithTag("spawned");
            FindSeasonObjectsInHierarchy(arObject2);
            arObject.SetActive(false);
            acunit.SetActive(true);
            

        }

        if (index == 24)
        {
            panelimages.SetActive(true);
            HighlightHeatpump("outerac");

            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[9].gameObject.SetActive(true);  // Show the first image
            }


        }

        if (index == 25)
        {
            
            
            

        }

        if (index == 26)
        {
            UnlightHeatpump("outerac", acwhite);
            GameObject arObject2 = GameObject.FindGameObjectWithTag("spawned");
            FindSeasonObjectsInHierarchy(arObject2);
            acdoor1.SetActive(false);
            acdoor2.SetActive(true);
            //HighlightHeatpump("doorac");
        }

        if (index == 27)
        {
            //UnlightHeatpump("doorac", acdoor);
            HighlightHeatpump("filtersac");

            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[10].gameObject.SetActive(true);  // Show the first image
            }


        }

        if (index == 28)
        {
            UnlightHeatpump("filtersac", acfilters);
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag
            FindSeasonObjectsInHierarchy(arObject);
            acdown1.SetActive(false);
            acdown2.SetActive(true);

           
            //HighlightHeatpump("lowerac");

            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[11].gameObject.SetActive(true);  // Show the first image
            }


        }

        if (index == 29)
        {

            //UnlightHeatpump("lowerac", acwhite);
        }

        if (index == 30)
        {
            GameObject arObject2 = GameObject.FindGameObjectWithTag("spawned");
            FindSeasonObjectsInHierarchy(arObject2);
            acunit.SetActive(false);
            z1.SetActive(true);
            z2.SetActive(true);
            z3.SetActive(true);
            heati.SetActive(true);
            
            //UnlightHeatpump("lowerac", acwhite);
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[12].gameObject.SetActive(true);  // Show the first image
            }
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


