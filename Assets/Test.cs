using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    [SerializeField] private Text text;

    private LoadBalancingClient _loadBalancingClient;

    public void Start()
    {
        text.text = "Start";

        _loadBalancingClient = new LoadBalancingClient();
        _loadBalancingClient.ConnectionCallbackTargets.Add(new ConnectCallback(text));
        _loadBalancingClient.ConnectUsingSettings(new AppSettings
        {
            AppIdRealtime = Important.ApplicationId
        });

        // ↓ If I comment out this line, it stops crashing.
        // Application.quitting += StopAllThreads;
    }

    private void StopAllThreads()
    {
        if (_loadBalancingClient != null && _loadBalancingClient.IsConnected)
        {
            _loadBalancingClient.Disconnect();
            _loadBalancingClient.LoadBalancingPeer.StopThread();
            _loadBalancingClient.LoadBalancingPeer.IsSimulationEnabled = false;
        }
        SupportClass.StopAllBackgroundCalls();
    }

    public void Update()
    {
        _loadBalancingClient.Service();
    }
}

// Only Output Log
public class ConnectCallback : IConnectionCallbacks
{
    private readonly Text _text;

    public ConnectCallback(Text text)
    {
        _text = text;
    }

    public void OnConnected() => _text.text = "Connected\n" + _text.text;
    public void OnConnectedToMaster() => _text.text = "ConnectedToMaster\n" + _text.text;
    public void OnDisconnected(DisconnectCause cause) => _text.text = "Disconnected: " + cause + "\n" + _text.text;
    public void OnRegionListReceived(RegionHandler regionHandler) => _text.text = "RegionListReceived\n" + _text.text;
    public void OnCustomAuthenticationResponse(Dictionary<string, object> data) => _text.text = "CustomAuthenticationResponse\n" + _text.text;
    public void OnCustomAuthenticationFailed(string debugMessage) => _text.text = "CustomAuthenticationFailed: " + debugMessage + "\n" + _text.text;
}
