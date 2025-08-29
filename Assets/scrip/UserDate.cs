using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
[System.Serializable]

public class UserDate
{

    public string UserName;
    public int Cash;
    public int BankBala;

    public UserDate(string Name, int cash, int bankBala)
    {
        UserName = Name;
        Cash = cash;
        BankBala = bankBala;
    }

   


}

