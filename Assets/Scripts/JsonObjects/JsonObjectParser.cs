using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class JsonObjectParser : MonoBehaviour
{
    [SerializeField]
    TextAsset cardsData;

    public List<CardView> GetnitCardsFromTextFile()
    {
        CardsData model = JsonUtility.FromJson<CardsData>(cardsData.text);
        return model.cardsData;
    }
}