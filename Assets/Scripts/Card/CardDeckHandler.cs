using NUnit.Framework;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class CardDeckHandler : NetworkBehaviour
{
    public Transform cardDeckParent;
    public GameObject cardPref;
    public GameObject playCardButton;
    public GameObject endTurnButton;

    List<CardHandler> availableCardsOnDesk = new List<CardHandler>();

    public Action<CardHandler , bool> cardClicked;
    CardHandler lastCardSelected = null;

    private List<CardHandler> cardAlreadyPlayed = new List<CardHandler>();

    public void StartDrawingCards(List<CardView> cardList)
    {
        foreach (var item in cardList)
        {
            GameObject card = Instantiate(cardPref,Vector3.zero , Quaternion.identity , cardDeckParent);
            card.GetComponent<CardHandler>().Init(item.id, item.cost, item.name, item.power , item.color , CardSelected);
            availableCardsOnDesk.Add(card.GetComponent<CardHandler>());
        }

        availableCardsOnDesk[3].EnableCard();
        availableCardsOnDesk[2].EnableCard();
        availableCardsOnDesk[1].EnableCard();
    }

    public void CardSelected(CardHandler card , bool isSelected)
    {
        playCardButton.SetActive(isSelected);

        if (lastCardSelected != null)
        {
            lastCardSelected.CardUnselected();
        }
        if (isSelected)
        {
            lastCardSelected = card;
        }
        else
        {
            lastCardSelected = null;
        }
    }

    public void PlayCard()
    {
        if (lastCardSelected == null) return;
        CardManager.instance.OnPlayCardClicked.Invoke(lastCardSelected.getCardId());
        cardAlreadyPlayed.Add(lastCardSelected);
        UpdateDeckCards();
    }

    public void UpdateDeckCards()
    {
        foreach (var item in availableCardsOnDesk)
        {
            if (cardAlreadyPlayed.Contains(item))
            {
                item.gameObject.SetActive(false);
            }
        }
    }
}
