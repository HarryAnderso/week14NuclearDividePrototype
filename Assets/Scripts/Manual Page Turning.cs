using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManualPageTurning : MonoBehaviour
{
    public Button nextPageButton;
    public Button previousPageButton;
    public List<Sprite> pageSpriteList = new List<Sprite>();
    public int pageIndex;
    public Image manualImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        ChangePage(0);
    }

    public void ChangePage(int indexChange)
    {
        pageIndex += indexChange;
        if (pageSpriteList[pageIndex] != null)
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
            nextPageButton.interactable = false;
        }
        else
        {
            nextPageButton.interactable = true;
        }
    }
}
