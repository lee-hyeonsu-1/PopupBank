using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public UserData userData;

    private void Awake()  //½Ì±ÛÅæ
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        userData = new UserData("ÀÌÇö¼ö", 100000, 50000);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public TextMeshProUGUI BankBalatmp;
    public TextMeshProUGUI cashtmp;
    public void Refresh()
    {
        cashtmp.text = String.Format("{0:N0}", userData.Cash);
        BankBalatmp.text = String.Format("{0:N0}", userData.BankBala);

    }
    
}
public class UserData
{
    private string name;
    private int cash;
    private int balance;

    public UserData(string name, int cash, int balance)
    {
        this.name = name;
        this.cash = cash;
        this.balance = balance;
    }

    public object BankBala { get; internal set; }
    public object Cash { get; internal set; }
    public string UserName { get; internal set; }

   
}
