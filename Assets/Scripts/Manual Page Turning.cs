using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ManualPageTurning : MonoBehaviour
{
    public Button nextPageButton;
    public Button previousPageButton;
    public List<Sprite> pageSpriteList = new List<Sprite>();
    public int pageIndex;
    public Image manualImage;
    public TMP_Text emergencytextbox;

    public List<CodeSolution> manualcodelist = new List<CodeSolution>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        ChangePage(0);
    }

    public void ChangePage(int indexChange)
    {
        pageIndex += indexChange;
        if(pageIndex <pageSpriteList.Count)
        {
            if (pageSpriteList[pageIndex] != null && pageIndex <= pageSpriteList.Count)
            {
                manualImage.sprite = pageSpriteList[pageIndex];
            }

            if (pageIndex == 0)
            {
                previousPageButton.interactable = false;
            }
            else
            {
                previousPageButton.interactable = true;
            }

            if (pageIndex == pageSpriteList.Count - 1)
            {
                //nextPageButton.interactable = false;
            }
            else
            {
                nextPageButton.interactable = true;
            }

            if(pageIndex == 5)
            {

            }
        }
        
        if(pageIndex >= pageSpriteList.Count)
        {
            foreach(CodeSolution wvf in manualcodelist)
            {
                string temp = wvf.code + ": "+ wvf.solutions[0].y + "/" + wvf.solutions[1].y + "/" + wvf.solutions[2].y + "/" + wvf.solutions[3].y + "/" + wvf.solutions[4].y + "/" + wvf.solutions[5].y +"\n";


                emergencytextbox.text += temp;
            }
        }
        else
        {
            emergencytextbox.text = "";
        }
    }

    public void ManualSetCode(CodeSolution mcs, int csi)
    {
        manualcodelist.Add(mcs);
    }
}
