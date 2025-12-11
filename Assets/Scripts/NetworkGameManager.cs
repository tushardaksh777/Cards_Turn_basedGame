using System;
using Unity.Netcode;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using static NetworkGameManager;

public class NetworkGameManager : NetworkBehaviour
{
    public enum PlayerType
    {
        you , opponenet
    }
    public static NetworkGameManager instance;

    public event OnCurrentPlayableTypeChanged onCurrentPlayableTypeChanged;
    public delegate void OnCurrentPlayableTypeChanged();

    public NetworkVariable<PlayerType> currentPlayablePlayerType = new NetworkVariable<PlayerType>();

    public Action canChangeCurrentPlayablePlayer;

    public PlayerType player = PlayerType.you;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        instance = this;

        canChangeCurrentPlayablePlayer += ChangePlayerType;
    }
    public override void OnNetworkSpawn()
    {
        Debug.Log("Network Spawn " + NetworkManager.Singleton.LocalClientId);
        if (NetworkManager.Singleton.LocalClientId == 0)
        {
            player = PlayerType.you;
        }
        else
        {
            player = PlayerType.opponenet;
        }

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnNetworkManager_ClientConnected;
        }

        //currentPlayablePlayerType.OnValueChanged += (PlayerType OldplayerType, PlayerType NewplayerType) => { onCurrentPlayableTypeChanged.Invoke(); };
    }

    public void OnNetworkManager_ClientConnected(ulong id)
    {
        if (NetworkManager.Singleton.ConnectedClientsList.Count == 2)
        {
            currentPlayablePlayerType.Value = PlayerType.you;
            TriggerOnGameStartedRpc();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameStartedRpc()
    {
        //GameStarted Event
        //onGameStarted.Invoke();
    }

    public bool CanPlayerSelectCard()
    {
        if (NetworkGameManager.instance.player != NetworkGameManager.instance.currentPlayablePlayerType.Value)
        {
            return false;
        }

        return true;
    }

    public void ChangePlayerType()
    {
        switch (currentPlayablePlayerType.Value)
        {
            default:
            case PlayerType.you:
                currentPlayablePlayerType.Value = PlayerType.opponenet;
                break;
            case PlayerType.opponenet:
                currentPlayablePlayerType.Value = PlayerType.you;
                break;
        }
    }
}
