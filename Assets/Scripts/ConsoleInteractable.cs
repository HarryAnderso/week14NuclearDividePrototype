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
    public GameObject itself;

    public GameObject codemanager;
    void Start()
    {
        codemanager = GameObject.Find("Code_Manager");

        if (itself.TryGetComponent(out Button button))
        {
            //adds a click listner for each type button
            //Debug.Log(index);
            button.onClick.AddListener(() => itself.GetComponent<ConsoleInteractable>().OnMouseDown());
        }
    }

    // Update is called once per frme
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        //prevents the player from clicking the same button twice in a row and changing the order of the code
        if (clicked == false)
        {
            order = codemanager.GetComponent<codeManager>().order;
            CurrentValue = 1;
            clicked = true;
            codemanager.GetComponent<codeManager>().order++;
        }
        else
        {
            codemanager.GetComponent<codeManager>().order--;
            CurrentValue = 0;
            clicked = false;
            order = codemanager.GetComponent<codeManager>().order;
        }
    }
}
