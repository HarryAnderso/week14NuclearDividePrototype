using UnityEngine;
using System.Collections;
using System;
using Unity.VisualScripting;
using UnityEngine.UI;

public class codeManager : MonoBehaviour
{

    public GameObject ReactorOne;

    public actionlist[] Interactables = new actionlist[6];
    public GameObject[] InteractableObjects = new GameObject[6];



    enum ReactorState
    {
       F43H,
       L1L3,
       P0K3,
    };

    public ReactorState ReactorOneState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < InteractableObjects.Length; i++)
        {

            
            Interactables[i] = new actionlist();
            Interactables[i].interactable = InteractableObjects[i];
            Interactables[i].DesiredValue = 0;
            InteractableObjects[i].GetComponent<ConsoleInteractable>().index = i;
            if (InteractableObjects[i].TryGetComponent(out Button button))
            {
                button.onClick.AddListener(BtInteractable);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (actionlist interactable in Interactables)
        {
            if(interactable.DesiredValue == 1)
            {
                Debug.Log("wow");
            }
        }
    }

    void BtInteractable()
    {
        
    }

    void ButtonClick(int index)
    {
        Interactables[index].DesiredValue = 1;
    }

    

}

 









public class actionlist
{
     public GameObject interactable;
     public float DesiredValue;
}

