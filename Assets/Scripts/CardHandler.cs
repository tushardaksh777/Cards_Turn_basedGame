using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using static NetworkGameManager;

public class CardHandler : MonoBehaviour
{
    int cardId = 0;
    public TextMeshProUGUI costtxt;
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardPower;
    public Image cardColor;
    public Button cardButton;

    public GameObject inActiveBG;
    public GameObject cardSelectedBG;
    int cost = 0;

    public System.Action<CardHandler , bool> OnCardClicked;
    protected bool isSelected = false;
    //List<Color> colors = new List<Color>() { Color() , Color.red , Color.green , Color.black};

    public void Init(int _cardId , int _cost , string _name , int _power, string _colorHEX , System.Action<CardHandler , bool> cardSelected)
    {
        cardId = _cardId;
        costtxt.text = _cost.ToString();
        cost = _cost;
        cardName.text = _name;
        cardPower.text = _power.ToString();

        Color color;
        ColorUtility.TryParseHtmlString(_colorHEX, out color);
        cardColor.color = color;


        inActiveBG.SetActive(true);
        cardButton.interactable = false;
        OnCardClicked += cardSelected;

        cardSelectedBG.SetActive(false);
    }
    public void InitForVisual(int _cardId, int _cost, string _name, int _power , string _colorHEX)
    {
        cardId = _cardId;
        costtxt.text = _cost.ToString();
        cost = _cost;
        cardName.text = _name;
        cardPower.text = _power.ToString();

        Color color;
        ColorUtility.TryParseHtmlString(_colorHEX, out color);
        cardColor.color = color;

        inActiveBG.SetActive(false);
        cardButton.interactable = false;
    }

    public void EnableCardOnlyForVisuals()
    {
        cardButton.interactable = false;
        inActiveBG.SetActive(false);
    }

    public void EnableCard()
    {
        cardButton.interactable = true;
        inActiveBG.SetActive(false);
    }
    public void DisableCard()
    {
        cardButton.interactable = false;
        inActiveBG.SetActive(true);
    }

    public void UpdateCardAccordingToTurn(int value)
    {
        if(value >= cost)
        {
            inActiveBG.SetActive(false);
            cardButton.interactable = true;
        }
    }

    public void CardSelected()
    {
        if (!NetworkGameManager.instance.CanPlayerSelectCard())
        {
            return;
        }

        isSelected = !isSelected;
        cardSelectedBG.SetActive(isSelected);

        OnCardClicked(this, isSelected);
        Debug.Log("Card id " + cardId + " selected");
    }

    public void CardUnselected()
    {
        Debug.Log("Card id " + cardId + " Unselected");
        cardSelectedBG.SetActive(false);
        isSelected = false;
    }

    public int getCardId()
    {
        return cardId;
    }
}
