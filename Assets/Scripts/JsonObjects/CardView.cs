using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[Serializable]
public class CardView
{
    public int id;
    public string name;
    public int cost;
    public int power;
    public string color;
}

[Serializable]
public class CardsData
{
    public List<CardView> cardsData;
}