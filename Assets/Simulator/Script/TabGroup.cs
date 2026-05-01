using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TabGroup : MonoBehaviour
{
    // public PanelGroup panelGroup;
    public List<TabButton> tabButtons;
    public Sprite tabIdleSprite;
    public Sprite tabHoverSprite;
    public Sprite tabActiveSprite;
    public Color tabIdleColor;
    public Color tabHoverColor;
    public Color tabActiveColor;
    public TabButton selectedTab;
    public int pageIndex;

    public void Previous() => ChangeTab(true);
    public void Next() => ChangeTab(false);

    internal void ChangeTab(bool isReverse = false)
    {
        if(isReverse) SetPageIndex(selectedTab, -1);
        if(!isReverse) SetPageIndex(selectedTab, 1);
    }

    public void Subscribe(TabButton button) 
    {
        if(tabButtons == null)
        {
            tabButtons = new List<TabButton>();
        }

        tabButtons.Add(button);
    }

    public void onTabEnter(TabButton button)
    {
        ResetTabs();
        if(selectedTab == null || button != selectedTab) 
        {
            // button.background.sprite = tabHoverSprite;
            button.background.color = tabHoverColor;
        }
    }

    public void onTabExit(TabButton button)
    {
        ResetTabs();
    }

    public void onTabSelected(TabButton button)
    {
        if(selectedTab != null)
        {
            selectedTab.Deselect();
        }
        
        selectedTab = button;

        selectedTab.Select();
        ResetTabs();
        // button.background.sprite = tabActiveSprite;
        button.background.color = tabActiveColor;
        SetPageIndex(button);
    }

    public void SetPageIndex(TabButton button, int addNumber = 0)
    {
        pageIndex = tabButtons.IndexOf(button);
        // panelGroup.SetPageIndex(pageIndex + addNumber);
    }
    public void ResetTabs()
    {
        foreach(TabButton button in tabButtons)
        {
            if(selectedTab != null && button == selectedTab) continue;
            // button.background.sprite = tabIdleSprite;
            button.background.color = tabIdleColor;
        }
    }

    public void Start()
    {
        selectedTab = tabButtons[0];
        selectedTab.background.color = tabActiveColor;
        // SetPageIndex(selectedTab);

        for(int i = 0; i < tabButtons.Count; i++)
        {
            if(i == 0) continue;
            // button.background.sprite = tabIdleSprite;
            tabButtons[i].background.color = tabIdleColor;
        }
    }
}
