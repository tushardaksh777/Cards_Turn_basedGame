using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using static NetworkGameManager;

public class CardManager : NetworkBehaviour
{
	public CardController you;
	public CardController Opponent;
	public CardDeckHandler deckHandler;

	public GameObject cardPref;

	public List<CardView> cardsData = new List<CardView>();
	public JsonObjectParser jsonObjectParser;

	public static CardManager instance = null;

	public Action<int> OnPlayCardClicked;

	NetworkList<int> totalCardsPlayed_you = new NetworkList<int>();
	NetworkList<int> totalCardsPlayed_opponent = new NetworkList<int>();

    NetworkList<int> totalScore_you = new NetworkList<int>();
    NetworkList<int> totalScore_opponent = new NetworkList<int>();


    public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();

		totalCardsPlayed_you.OnListChanged += OnYouListChanged;
		totalCardsPlayed_opponent.OnListChanged += OnOpponentListChanged;
	}

	public override void OnNetworkDespawn()
	{
		base.OnNetworkDespawn();
		totalCardsPlayed_you.OnListChanged -= OnYouListChanged;
		totalCardsPlayed_opponent.OnListChanged -= OnOpponentListChanged;
	}

	private void Awake()
	{
		if(instance != null)
		{
			Destroy(gameObject);
		}
		instance = this;
	}

	void Start()
	{
		OnPlayCardClicked += OnPlayCard;
		cardsData = jsonObjectParser.GetnitCardsFromTextFile();
		Debug.Log("Cards data "+cardsData.Count);

		if (cardsData.Count > 0)
		{
			deckHandler.StartDrawingCards(cardsData);
		}
	}

	public CardView GetCardJsonById(int id)
	{
		return cardsData.Find((item) => item.id == id);
	}

	public void OnPlayCard(int id)
	{
		RpcParams rpc = new RpcParams();
		SendCardIdServerRpc(id , NetworkGameManager.instance.player);
	}

	[Rpc(SendTo.Server)]
	private void SendCardIdServerRpc(int cardId, NetworkGameManager.PlayerType player)
	{
		bool isMyCard = (NetworkGameManager.instance.player == player);

		Debug.Log("Sender id " + player + " Card id " + cardId);

		if (isMyCard)
		{
			totalCardsPlayed_you.Add(cardId);
			totalScore_you.Add(cardId);
		}
		else
		{
			totalCardsPlayed_opponent.Add(cardId);
			totalScore_opponent.Add(cardId);

        }

        switch (NetworkGameManager.instance.currentPlayablePlayerType.Value)
        {
            default:
            case PlayerType.you:
                NetworkGameManager.instance.currentPlayablePlayerType.Value = PlayerType.opponenet;
                break;
            case PlayerType.opponenet:
                NetworkGameManager.instance.currentPlayablePlayerType.Value = PlayerType.you;
                break;
        }

        //NetworkGameManager.instance.canChangeCurrentPlayablePlayer.Invoke();

		//RevealCardClientRpc(cardId, player);
	}

	[ClientRpc]
	private void RevealCardClientRpc(int cardId , NetworkGameManager.PlayerType player)
	{
		bool isMyCard = (NetworkGameManager.instance.player == player);
		List <CardView> cardViews = new List <CardView>();
		
		//Getting list according to the sender 
		if (player == NetworkGameManager.PlayerType.you)
		{
			cardViews = GetCardDataListByList(totalCardsPlayed_you);
			Debug.Log("TOtal card played you " + totalCardsPlayed_you.Count + "  Recieved list " + cardViews.Count);
		}
		else
		{
			cardViews = GetCardDataListByList(totalCardsPlayed_opponent);
			Debug.Log("TOtal card played opponent " + totalCardsPlayed_opponent.Count + "  Recieved list " + cardViews.Count);
		}

		if(NetworkGameManager.instance.player == NetworkGameManager.PlayerType.you)
		{
			you.UpdateCardsDeck(cardViews);
			Debug.Log("Update Card Deck you " + totalCardsPlayed_you.Count + "  Recieved list " + cardViews.Count);
		}
		else
		{
			Opponent.UpdateCardsDeck(cardViews);
			Debug.Log("Update Card Deck opponent " + totalCardsPlayed_opponent.Count + "  Recieved list " + cardViews.Count);
		}
	}

	public CardView GetCardDataById(int id)
	{
		CardView cardView = cardsData.Find(item => item.id == id);
		return cardView;
	}
	public List<CardView> GetCardDataListByList(NetworkList<int> ids)
	{
		List<CardView> cardViews = cardsData.FindAll(item => ids.Contains(item.id));
		return cardViews;
	}


	private void OnYouListChanged(NetworkListEvent<int> changeEvent)
	{
		UnityEngine.Debug.Log("you list count is "+totalCardsPlayed_you.Count);

		List<CardView> cardViews = GetCardDataListByList(totalCardsPlayed_you);
		
		if (NetworkGameManager.instance.player == NetworkGameManager.PlayerType.you)
		{
			you.UpdateCardsDeck(cardViews);
			Debug.Log("Update Card Deck you " + totalCardsPlayed_you.Count + "  Recieved list " + cardViews.Count);
		}
		else
		{
			Opponent.UpdateCardsDeck(cardViews);
			Debug.Log("Update Card Deck opponent " + totalCardsPlayed_opponent.Count + "  Recieved list " + cardViews.Count);
		}
	}

	private void OnOpponentListChanged(NetworkListEvent<int> changeEvent)
	{
		UnityEngine.Debug.LogError("you list count is " + totalCardsPlayed_opponent);
		List<CardView> cardViews = GetCardDataListByList(totalCardsPlayed_opponent);

		if (NetworkGameManager.instance.player == NetworkGameManager.PlayerType.you)
		{
			if(NetworkGameManager.instance.currentPlayablePlayerType.Value == NetworkGameManager.instance.player)
			{
                you.UpdateCardsDeck(cardViews);
			}
			else
			{
				Opponent.UpdateCardsDeck(cardViews);
			}

				Debug.Log("Update Card Deck you " + totalCardsPlayed_you.Count + "  Recieved list " + cardViews.Count);
		}
		else
		 {
			
			if(NetworkGameManager.instance.currentPlayablePlayerType.Value == NetworkGameManager.instance.player)
			{
                you.UpdateCardsDeck(cardViews);
			}
			else
			{
                Opponent.UpdateCardsDeck(cardViews);
            }


				Debug.Log("Update Card Deck opponent " + totalCardsPlayed_opponent.Count + "  Recieved list " + cardViews.Count);
		}
	}
}
