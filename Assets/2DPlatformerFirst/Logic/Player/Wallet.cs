using System;
using System.Collections.Generic;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    private int _coins;    

    public Wallet()
    {
        _coins = 0;
    }

    public int Coins => _coins;

    public void AddCoin()
    {
        _coins++;
        Debug.Log(_coins);
    }
}
