using UnityEngine;
using UnityEngine.UI;

public class ConsoleInteractable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int index;
    public int CurrentValue;

    public bool clicked;
    //order right now is unused but still tracked
    public int order;

    public GameObject codemanager;
    public Image interactableImage;
    void Start()
    {
        codemanager = GameObject.Find("Code_Manager");
        interactableImage = GetComponent<Image>();
        interactableImage.color = Color.gray;
        if (TryGetComponent(out Button button))
        {
            //adds a click listner for each type button
            //Debug.Log(index);
            button.onClick.AddListener(() => GetComponent<ConsoleInteractable>().OnMouseDown());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        ButtonPress();
    }

    public void ButtonPress()
    {
        //prevents the player from clicking the same button twice in a row and changing the order of the code
        if (clicked == false)
        {
            order = codemanager.GetComponent<codeManager>().order;
            CurrentValue = 1;
            clicked = true;
            codemanager.GetComponent<codeManager>().order++;
            interactableImage.color = Color.white;
        }
        else
        {
            codemanager.GetComponent<codeManager>().order--;
            CurrentValue = 0;
            clicked = false;
            order = codemanager.GetComponent<codeManager>().order;
            interactableImage.color = Color.gray;
        }
    }

    public void ResetInteractable()
    {
        interactableImage.color = Color.gray;
        CurrentValue = 0;
        order = 0;
        clicked = false;
    }
}
