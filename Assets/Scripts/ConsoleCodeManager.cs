using UnityEngine;
using System.Collections;
using System;
using Unity.VisualScripting;

public class codeManager : MonoBehaviour
{

    public GameObject ReactorOne;

    public actionlist[] Interactables = new actionlist[3];
    public GameObject[] InteractableObjects = new GameObject[3];
    public enum ReactorState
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
            //In
            //Interactables[i].GameObject = InteractableObjects[i];
            //Interactables[i].DesiredValue = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}

public class actionlist
{
     GameObject GameObject;
     float DesiredValue;
}

