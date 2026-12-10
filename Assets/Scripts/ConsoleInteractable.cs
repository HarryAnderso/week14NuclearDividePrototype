using UnityEngine;
using UnityEngine.UI;

public class ConsoleInteractable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int index;
    public int CurrentValue;

    public bool clicked;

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
        if (clicked == false)
        {
            order = codemanager.GetComponent<codeManager>().order;
            CurrentValue = 1;
            clicked = true;
            codemanager.GetComponent<codeManager>().order++;
        }
    }
}
