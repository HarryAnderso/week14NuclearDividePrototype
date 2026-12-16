using UnityEngine;
using System.Collections;
//using System;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;


public class codeManager : MonoBehaviour
{
    //reference for the first reactor, solely used for setting the code and the reactor state
    public GameObject ReactorOne;
    //the list of actions needed to solve the code for the reactor
    public actionlist[] Interactables = new actionlist[6];
    //list of all the console components needed to solve a code
    public GameObject[] InteractableObjects = new GameObject[6];

    
    public GameObject SubmitButton;
    public GameObject ResetButton;

    public TMP_Text codeDisplay;

    public GameObject manu;

    public int codeindex;

    public int order;

    //right now I dont think these are used, but keep them anyways
    public enum ReactorState
    {
        F43H,
        L1L3,
        P0K3,
    };

    //this is used
    List<string> codes = new List<string>() { "F43H", "L1L3", "P0K3" };
    //essentially a double sided list, the first is the code, the second is a vector that tracks the index and the desired value(rn meaning if the button is pressed or not)
    List<CodeSolution> codeSolutions = new List<CodeSolution>();
    public List<CodeSolution> CodeSolutions => codeSolutions;
    //also unused, but keep it for now
    public ReactorState ReactorOneState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetButton.GetComponent<Button>().onClick.AddListener(Reset);
        SubmitButton.GetComponent<Button>().onClick.AddListener(submit);
        //sets up the loop that sets the list that contains each console element's reference, and it's desired value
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
            //sphagetti code dictates that ConsoleInteractable needs a reference to itself, so this is how I do it
            //InteractableObjects[i].GetComponent<ConsoleInteractable>().gameObject = InteractableObjects[i];

        }
        
        CodeSetter();
        PickCode();
    }

    // Update is called once per frame
    void Update()
    {

    }
    //resets the current value, order, and clicked state of every console element
    public void Reset()
    {
        foreach (actionlist interactable in Interactables)
        {
            if (interactable != null)
            {
                interactable.interactable.GetComponent<ConsoleInteractable>().ResetInteractable();
                order = 0;

            }
        }
    }

    public void submit()
    {
        List<Vector2> currentSolution = new List<Vector2>();


        foreach(actionlist interactable in Interactables)
        {
            //this code will need to be adjusted in the feature to accomodate push order
            //right now this just maps every console interactble into a vector that can be compared to the solutions element of each code solution
            currentSolution.Add(new Vector2(interactable.interactable.GetComponent<ConsoleInteractable>().index, interactable.interactable.GetComponent<ConsoleInteractable>().CurrentValue));
        }
        //Debug.Log(currentSolution.Count + " " + codeSolutions[codeindex].solutions.Count);
        for (int i = 0; i < Interactables.Length; i++)
        {
            //checks for immediate failure and boots you out of the function when failed
            if(currentSolution[i] != codeSolutions[codeindex].solutions[i])
            {
                //keep the debugs until we add visual feedback
                Debug.Log("Incorrect");
                Reset();
                return;
            }
        }
        Debug.Log("Correct");
        //sets the reactor state to stable when the code is solved
        ReactorOne.GetComponent<Reactor>().reactorState = Reactor.ReactorState.Stable;
        //clears the actions pressed, then picks a new code
        Reset();
        PickCode();
    }

    public void CodeSetter()
    {

        int codeSetterIndex = 0;
        //this loop makes every code have a associated list of solutions. each solution contains a index for a console element, and the desired value
        foreach (string code in codes)
        {
            codeSolutions.Add(new CodeSolution());
            codeSolutions[codeSetterIndex].code = code;


            List<Vector2> tempsol = new List<Vector2>();

            for (int q = 0; q < Interactables.Length; q++)
            {
                //this is where the desired value for every interacable is set
                Vector2 tempsolutionv = new Vector2(q, Random.Range(0, 2));
                //tempsol.Add(tempsolutionv);
                codeSolutions[codeSetterIndex].solutions.Add(tempsolutionv);
            }

            //codeSolutions[codeSetterIndex].solutions = tempsol;

            

            foreach (Vector2 solution in codeSolutions[codeSetterIndex].solutions)
            {
                //Debug.Log(solution.x + " " +solution.y);
                
            }
            //this log just displays the solution for each code, remove it once the manual works
            Debug.Log(codeSolutions[codeSetterIndex].code + " 1:" + codeSolutions[codeSetterIndex].solutions[0].y + " 2:" + codeSolutions[codeSetterIndex].solutions[1].y + " 3:" + codeSolutions[codeSetterIndex].solutions[2].y + " 4:" + codeSolutions[codeSetterIndex].solutions[3].y + " 5:" + codeSolutions[codeSetterIndex].solutions[4].y + " 6:" + codeSolutions[codeSetterIndex].solutions[5].y);
            manu.GetComponent<ManualPageTurning>().ManualSetCode(codeSolutions[codeSetterIndex], codeSetterIndex);
            // manu.ManualSetCode(codeSolutions[codeSetterIndex], codeSetterIndex);
            
            codeSetterIndex++;

            tempsol.Clear();

        }

    }

    public void PickCode()
    {
        //picks a random code
         codeindex = Random.Range(0, codes.Count);
        //temp for testing, remove later
        //codeindex = 0;
        ReactorOne.GetComponent<Reactor>().ReactorCode = codes[codeindex];

        codeDisplay.text = ("Code: " + codes[codeindex]);
    }
}
//action lists dictate the desired value of each console element, and contain a reference to the actual gameobject
public class actionlist
{
     public GameObject interactable;
     public float DesiredValue;
}

//each code is set up into a code solution, which has a string of the code, and the list of desired values for each console element
public class  CodeSolution
{
    //x is the button index, y is the desired value
    public List<Vector2> solutions = new List<Vector2>();

    public string code;
    
}


