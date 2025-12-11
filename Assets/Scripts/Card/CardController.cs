using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class CardController : NetworkBehaviour
{
    public GameObject EmptyText;
    public Transform cardDeckParent;
    public GameObject cardPrefab;
    public TextMeshProUGUI scoreTxt;
    public TextMeshProUGUI cardLeftTxt;
    public TextMeshProUGUI cardCountTxt;

    protected int limitCardCount = 0;

    List<CardView> availableCardsOnDesk = new List<CardView>();

    private void Start()
    {
        CheckForDeckAvailablity();
    }


    public void UpdateCardsDeck(List<CardView> cardlist)
    {
        List<CardView> newCardViews = new List<CardView>();
        UpdateScore(cardlist);

        newCardViews = cardlist.FindAll((item) => !availableCardsOnDesk.Contains(item));

        StartDrawingCards(newCardViews);
        CheckForDeckAvailablity();
    }
    public void StartDrawingCards(List<CardView> cardList)
    {
        foreach (var item in cardList)
        {
            GameObject card = Instantiate(cardPrefab, Vector3.zero, Quaternion.identity, cardDeckParent);
            card.GetComponent<CardHandler>().InitForVisual(item.id, item.cost, item.name, item.power , item.color);
            availableCardsOnDesk.Add(item);
        }
    }

    protected void CheckForDeckAvailablity()
    {
        if (availableCardsOnDesk.Count > 0)
        {
            EmptyText.SetActive(false);
            cardDeckParent.gameObject.SetActive(true);
        }
        else
        {
            EmptyText.SetActive(true);
            cardDeckParent.gameObject.SetActive(false);
        }
    }

    protected void UpdateScore(List<CardView> cardlist)
    {
        int score = 0;
        for (int i = 0; i < cardlist.Count; i++)
        {
            score += cardlist[i].power;
        }
        scoreTxt.text = "Score : " + score;
        cardCountTxt.text = availableCardsOnDesk.Count + "/" + limitCardCount;
        cardLeftTxt.text = (limitCardCount - availableCardsOnDesk.Count).ToString() + " Cards Left";
    }
}
