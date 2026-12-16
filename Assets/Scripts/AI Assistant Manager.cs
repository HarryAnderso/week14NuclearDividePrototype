using UnityEngine;

public class AIAssistantManager : MonoBehaviour
{
    public float resourceMeter = 100;
    public float resourceCost = 10;
    [SerializeField]
    private codeManager consoleCodeRef;
    int puzzleSolutionCount = 0;

    public void AISolutionRequest()
    {
        if (resourceMeter > 60)
        {
            puzzleSolutionCount = 6;
        }
        else if (resourceMeter > 40)
        {
            puzzleSolutionCount = Random.Range(3,6);
        }
        else if(resourceMeter > 20)
        {
            puzzleSolutionCount = Random.Range(1, 3);
        }

        resourceMeter -= resourceCost;

        for (int i = 0; i < puzzleSolutionCount; i++)
        {
            if (consoleCodeRef.CodeSolutions[consoleCodeRef.codeindex].solutions[i].y != consoleCodeRef.InteractableObjects[i].GetComponent<ConsoleInteractable>().CurrentValue)
            {
                consoleCodeRef.InteractableObjects[i].GetComponent<ConsoleInteractable>().ButtonPress();
            }
        }
    }
}
