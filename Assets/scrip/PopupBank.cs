using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopupBank : MonoBehaviour
{

    public GameObject panel;
    public GameObject main;

    void Start()
    {

    }

    
    public void TogglePanel()
    {
        if (panel != null)
        panel.SetActive(!panel.activeSelf);
        main.SetActive(!panel.activeSelf);
    }

  
     // Update is called once per frame
    void Update()
    {
        
    }
}
