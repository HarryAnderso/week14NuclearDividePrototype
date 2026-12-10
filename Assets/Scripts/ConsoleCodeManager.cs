using UnityEngine;
using System.Collections;
//using System;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;


public class codeManager : MonoBehaviour
{

    public GameObject ReactorOne;
    //the list of actions needed to solve the code for the reactor
    public actionlist[] Interactables = new actionlist[6];
    //list of all the console components needed to solve a code
    public GameObject[] InteractableObjects = new GameObject[6];

    public GameObject SubmitButton;
    public GameObject ResetButton;

    public int order;
    public enum ReactorState
    {
        F43H,
        L1L3,
        P0K3,
    };

    List<string> codes = new List<string>() { "F43H", "L1L3", "P0K3" };

    List<CodeSolution> codeSolutions = new List<CodeSolution>();

    public ReactorState ReactorOneState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetButton.GetComponent<Button>().onClick.AddListener(Reset);

        for (int i = 0; i < InteractableObjects.Length; i++)
        {

            //The game starts with a list of interactable console gameojbects(buttons etc). this assigns each a action list with a desired value and reference to itself
            Interactables[i] = new actionlist();
            //sets the interactable gameobject of the action list to the actual game objects
            Interactables[i].interactable = InteractableObjects[i];
            //neutral state for each interactable is 0
            Interactables[i].DesiredValue = 0;
            //required for indexing
            Interactables[i].interactable.AddComponent<ConsoleInteractable>();
            InteractableObjects[i].GetComponent<ConsoleInteractable>().index = i;
            InteractableObjects[i].GetComponent<ConsoleInteractable>().itself = InteractableObjects[i];
            if (InteractableObjects[i].TryGetComponent(out Button button))
            {
                //adds a click listner for each type button
                //Debug.Log(i);
                //button.onClick.AddListener(() =>BtInteractable(Interactables[i].interactable.GetComponent<ConsoleInteractable>().index));
            }

        }

        CodeSetter();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void BtInteractable(int l)
    {
        Debug.Log(l);
    }

    void ButtonClick(int index)
    {
        Interactables[index].DesiredValue = 1;
    }

    public void Reset()
    {
        foreach (actionlist interactable in Interactables)
        {
            if (interactable != null)
            {
                interactable.interactable.GetComponent<ConsoleInteractable>().CurrentValue = 0;
                interactable.interactable.GetComponent<ConsoleInteractable>().order = 0;
                interactable.interactable.GetComponent<ConsoleInteractable>().clicked = false;
                order = 0;

            }
        }
    }

    public void CodeSetter()
    {
        int codeSetterIndex = 0;
        foreach (string code in codes)
        {
            codeSolutions.Add(new CodeSolution());
            codeSolutions[codeSetterIndex].code = code;


            List<Vector2> tempsol = new List<Vector2>();

            for (int q = 0; q < Interactables.Length; q++)
            {
                Vector2 tempsolutionv = new Vector2(q, Random.Range(0, 2));
                tempsol.Add(tempsolutionv);
            }

            codeSolutions[codeSetterIndex].solutions = tempsol;

            

            foreach (Vector2 solution in codeSolutions[codeSetterIndex].solutions)
            {
                Debug.Log(solution.x + " " +solution.y);
            }

            codeSetterIndex++;
        }

    }

    public void PickCode()
    {
        
    }
}
public class actionlist
{
     public GameObject interactable;
     public float DesiredValue;
}

public class  CodeSolution
{
    //x is the button index, y is the desired value
    public List<Vector2> solutions = new List<Vector2>();

    public string code;
    
}


