using System;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace ReactorDuo
{
   
    public class PhotonRoom : MonoBehaviourPunCallbacks, IOnEventCallback
    {
        [Header("Mismo nombre de sala en los dos equipos")]
        [SerializeField] private string roomName = "ReactorDuo_Practica";

        private const byte InteractEvent = 21;
        private const string SlotKey = "rd_slot";
        private const string StateKey = "rd_state";

        private GameDirector game;
        private bool connecting;

        public int LocalSlot { get; private set; }

        public override void OnEnable()
        {
            base.OnEnable(); 
            GameBootstrap.WorldReady += OnWorldReady;
            if (GameDirector.Instance != null)
                OnWorldReady(GameDirector.Instance);
        }

        public override void OnDisable()
        {
            GameBootstrap.WorldReady -= OnWorldReady;
            if (game != null)
            {
                game.InteractionRequested -= RequestInteraction;
                game.StateChanged -= PublishState;
            }
            base.OnDisable();
        }

        private void OnWorldReady(GameDirector director)
        {
            if (director == null) return;
            if (game != director)
            {
                if (game != null)
                {
                    game.InteractionRequested -= RequestInteraction;
                    game.StateChanged -= PublishState;
                }
                game = director;
                game.InteractionRequested += RequestInteraction;
                game.StateChanged += PublishState;
            }

            game.ConfigureNetworkMode(true, PhotonNetwork.IsMasterClient);
            if (PhotonNetwork.IsConnectedAndReady) JoinRoom();
            else if (!connecting)
            {
                connecting = true;
                PhotonNetwork.GameVersion = "ReactorDuo_1";
                PhotonNetwork.ConnectUsingSettings();
                Debug.Log("[Photon] Conectando al servidor...");
            }
        }

        public override void OnConnectedToMaster()
        {
            connecting = false;
            JoinRoom();
        }

        private void JoinRoom()
        {
            if (PhotonNetwork.InRoom) return;
            PhotonNetwork.JoinOrCreateRoom(
                roomName,
                new RoomOptions { MaxPlayers = 2 },
                TypedLobby.Default);
        }

        public override void OnJoinedRoom()
        {
            if (game == null) game = GameDirector.Instance;
            if (game == null)
            {
                Debug.LogError("[Photon] El mundo no está listo. Revisa GameBootstrap.");
                return;
            }

            game.ConfigureNetworkMode(true, PhotonNetwork.IsMasterClient);
            LocalSlot = ChooseFreeSlot();
            if (LocalSlot == 0)
            {
                Debug.LogError("[Photon] No hay slot disponible.");
                return;
            }
            PhotonNetwork.LocalPlayer.SetCustomProperties(
                new Hashtable { { SlotKey, LocalSlot } });

        
            if (PhotonNetwork.IsMasterClient)
                PublishState(game.ExportState());
            else
                LoadRoomState();

            Vector3 spawn = LocalSlot == 1
                ? new Vector3(-7.3f, -3.18f, 0f)
                : new Vector3(7.4f, -3.18f, 0f);

            PhotonNetwork.Instantiate("Player", spawn, Quaternion.identity,
                0, new object[] { LocalSlot });
            Debug.Log("[Photon] Sala " + roomName + "; soy J" + LocalSlot);
        }

        private int ChooseFreeSlot()
        {
            foreach (Player other in PhotonNetwork.PlayerListOthers)
            {
                if (other.CustomProperties.TryGetValue(SlotKey, out object value) && value is int occupied)
                    return occupied == 1 ? 2 : 1;
            }

            int smallestActor = PhotonNetwork.LocalPlayer.ActorNumber;
            foreach (Player other in PhotonNetwork.PlayerListOthers)
                smallestActor = Mathf.Min(smallestActor, other.ActorNumber);
            return PhotonNetwork.LocalPlayer.ActorNumber == smallestActor ? 1 : 2;
        }

        private void RequestInteraction(int slot)
        {
            if (!PhotonNetwork.InRoom || game == null || slot != LocalSlot) return;

            if (PhotonNetwork.IsMasterClient)
            {
                game.AuthorityInteract(slot);
            }
            else
            {
                PhotonNetwork.RaiseEvent(
                    InteractEvent,
                    slot,
                    new RaiseEventOptions { Receivers = ReceiverGroup.MasterClient },
                    SendOptions.SendReliable);
            }
        }

        public void OnEvent(EventData eventData)
        {
            if (eventData.Code != InteractEvent || !PhotonNetwork.IsMasterClient || game == null)
                return;
            if (!(eventData.CustomData is int requestedSlot)) return;
            Player sender = PhotonNetwork.CurrentRoom.GetPlayer(eventData.Sender);
            if (sender == null ||
                !sender.CustomProperties.TryGetValue(SlotKey, out object slotValue) ||
                !(slotValue is int assignedSlot) ||
                requestedSlot != assignedSlot)
                return;

            game.AuthorityInteract(requestedSlot);
        }

        private void PublishState(string packet)
        {
            if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient || string.IsNullOrEmpty(packet))
                return;
            PhotonNetwork.CurrentRoom.SetCustomProperties(
                new Hashtable { { StateKey, packet } });
        }

        private void LoadRoomState()
        {
            if (game == null || PhotonNetwork.CurrentRoom == null) return;
            if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(StateKey, out object value)
                && value is string packet)
                game.ApplyRemoteState(packet);
        }

        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            if (PhotonNetwork.IsMasterClient || game == null) return;
            if (propertiesThatChanged.TryGetValue(StateKey, out object value)
                && value is string packet)
                game.ApplyRemoteState(packet);
        }

        public override void OnMasterClientSwitched(Player newMasterClient)
        {
            if (game == null) return;
            game.ConfigureNetworkMode(true, PhotonNetwork.IsMasterClient);
            if (PhotonNetwork.IsMasterClient)
                PublishState(game.ExportState());
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
            if (PhotonNetwork.IsMasterClient && game != null)
                game.ResetState();
        }

        public override void OnJoinRoomFailed(short returnCode, string message)
        {
            Debug.LogError("[Photon] No se pudo entrar en la sala: " + message +
                " (puede estar llena). Cambia Room Name para crear otra.");
        }

        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            Debug.LogError("[Photon] No se pudo crear la sala: " + message);
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
            connecting = false;
            Debug.LogError("[Photon] Desconectado: " + cause);
        }
    }
}
