using System;
using System.Globalization;
using UnityEngine;

namespace ReactorDuo
{
    
    public class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }
        public const int CellCount = 4;
        public const float GateOpenSeconds = 12f;

        
        public event Action<int> InteractionRequested;
        
        public event Action<string> StateChanged;

        public bool ExternalAuthority { get; private set; }
        public bool IsStateAuthority { get; private set; } = true;
        public int DeliveredCount { get; private set; }
        public bool GateIsOpen { get; private set; }
        public float GateRemaining { get; private set; }
        public bool HasWon { get; private set; }
        public string Hint { get; private set; } = "Recoged las 4 baterias y llevadlas al reactor.";
        public Vector2 ReactorPosition { get; private set; } = new Vector2(-6.15f, -3.05f);
        public Vector2 SwitchPosition { get; private set; } = new Vector2(-1.2f, -3.02f);

        private readonly PlayerCharacter[] players = new PlayerCharacter[2];
        private readonly EnergyCell[] cells = new EnergyCell[CellCount];
        private GateController gate;
        private SwitchController machineSwitch;
        private ReactorController reactor;
        private int revision = 1;
        private float stateBroadcastCounter;
        private float hintUntil = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Initialize(EnergyCell[] allCells, GateController gateController,
                               SwitchController lever, ReactorController reactorMachine)
        {
            for (int i = 0; i < CellCount; i++) cells[i] = allCells[i];
            gate = gateController;
            machineSwitch = lever;
            reactor = reactorMachine;
            ResetState(false);
        }

        public void ConfigureNetworkMode(bool enabled, bool amMasterClient)
        {
            ExternalAuthority = enabled;
            IsStateAuthority = !enabled || amMasterClient;
        }

        public void RegisterPlayer(int index, PlayerCharacter character)
        {
            if (index < 1 || index > 2) { Debug.LogWarning("Player index must be 1 or 2"); return; }
            players[index - 1] = character;
            RefreshCells();
        }

        public PlayerCharacter GetPlayer(int index)
        {
            return index >= 1 && index <= 2 ? players[index - 1] : null;
        }

        
        public void RequestInteraction(PlayerCharacter character)
        {
            if (character == null || HasWon) return;
            if (ExternalAuthority)
            {
                if (InteractionRequested != null) InteractionRequested(character.PlayerIndex);
            }
            else
            {
                AuthorityInteract(character.PlayerIndex);
            }
        }

    
        public void AuthorityInteract(int playerIndex)
        {
            if (!IsStateAuthority || HasWon) return;
            PlayerCharacter player = GetPlayer(playerIndex);
            if (player == null) return;
            Vector2 pos = player.transform.position;
            int carrying = -1;
            for (int i = 0; i < CellCount; i++)
                if (cells[i].State == playerIndex) carrying = i;

            if (carrying >= 0 && Vector2.Distance(pos, ReactorPosition) < 1.65f)
            {
                cells[carrying].ApplyState(3, null);
                DeliveredCount++;
                reactor.SetCount(DeliveredCount);
                GameAudio.PlayDeposit();
                ShowHint("Bateria entregada. Quedan " + (CellCount - DeliveredCount) + ".");
                if (DeliveredCount == CellCount)
                {
                    HasWon = true;
                    ShowHint("MISIÓN COMPLETADA", 30f);
                    GameAudio.PlayWin();
                }
                NotifyChange();
                return;
            }

            if (Vector2.Distance(pos, SwitchPosition) < 1.55f)
            {
                ChangeGate(!GateIsOpen, !GateIsOpen ? GateOpenSeconds : 0f);
                GameAudio.PlayLever();
                ShowHint(GateIsOpen ? "Barrera abierta: aprovechad los 12 segundos." : "Barrera cerrada.");
                NotifyChange();
                return;
            }

            if (carrying < 0)
            {
                for (int i = 0; i < CellCount; i++)
                {
                    if (cells[i].State == 0 && Vector2.Distance(pos, cells[i].transform.position) < 1.35f)
                    {
                        cells[i].ApplyState(playerIndex, player);
                        GameAudio.PlayPickup();
                        ShowHint("Jugador " + playerIndex + " lleva una bateria. ¡Al reactor!");
                        NotifyChange();
                        return;
                    }
                }
            }

            ShowHint(carrying >= 0 ? "Lleva la bateria al reactor de la izquierda." : "Acercate a una bateria, la palanca o el reactor.");
        }

        private void ChangeGate(bool open, float seconds)
        {
            GateIsOpen = open;
            GateRemaining = open ? Mathf.Max(0f, seconds) : 0f;
            if (gate != null) gate.SetOpen(open);
            if (machineSwitch != null) machineSwitch.SetOpen(open);
        }

        public void ResetState(bool broadcast = true)
        {
            if (ExternalAuthority && !IsStateAuthority) return;
            HasWon = false;
            DeliveredCount = 0;
            ChangeGate(false, 0);
            for (int i = 0; i < CellCount; i++)
                if (cells[i] != null) cells[i].ApplyState(0, null);
            if (reactor != null) reactor.SetCount(0);
            for (int i = 0; i < players.Length; i++)
                if (players[i] != null && players[i].AcceptsLocalInput) players[i].TeleportToSpawn();
            ShowHint("Recoged las 4 baterias y llevadlas al reactor.", 5f);
            if (broadcast) NotifyChange();
        }

        private void Update()
        {
            if (GateIsOpen)
            {
                GateRemaining = Mathf.Max(0, GateRemaining - Time.deltaTime);
                if (IsStateAuthority && GateRemaining <= 0)
                {
                    ChangeGate(false, 0);
                    ShowHint("La barrera se ha cerrado. Volved a la palanca.");
                    NotifyChange();
                }
                else if (ExternalAuthority && IsStateAuthority)
                {
                    
                    stateBroadcastCounter += Time.deltaTime;
                    if (stateBroadcastCounter >= 0.5f)
                    {
                        stateBroadcastCounter = 0;
                        if (StateChanged != null) StateChanged(ExportState());
                    }
                }
            }
            if (hintUntil > 0 && Time.time > hintUntil)
            {
                hintUntil = -1;
                Hint = "Bateria + reactor | Palanca = abrir/cerrar barrera";
            }
            if (!ExternalAuthority && Input.GetKeyDown(KeyCode.R)) ResetState();
        }

        private void NotifyChange()
        {
            revision++;
            stateBroadcastCounter = 0;
            if (StateChanged != null) StateChanged(ExportState());
        }

        private void ShowHint(string hint, float seconds = 3.2f)
        {
            Hint = hint;
            hintUntil = Time.time + seconds;
        }

        
        public string ExportState()
        {
            string cellStates = "";
            for (int i = 0; i < CellCount; i++)
                cellStates += (i == 0 ? "" : ",") + cells[i].State;
            return revision.ToString(CultureInfo.InvariantCulture) + "|" +
                (GateIsOpen ? "1" : "0") + "|" +
                GateRemaining.ToString("F3", CultureInfo.InvariantCulture) + "|" +
                cellStates + "|" + (HasWon ? "1" : "0");
        }

        
        public void ApplyRemoteState(string packet)
        {
            if (string.IsNullOrEmpty(packet)) return;
            string[] parts = packet.Split('|');
            if (parts.Length != 5) return;
            int remoteRevision;
            float seconds;
            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out remoteRevision)) return;
            if (!float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds)) return;
            if (remoteRevision < revision) return;
            string[] states = parts[3].Split(',');
            if (states.Length != CellCount) return;
            int[] decoded = new int[CellCount];
            for (int i = 0; i < CellCount; i++)
            {
                if (!int.TryParse(states[i], out decoded[i]) || decoded[i] < 0 || decoded[i] > 3) return;
            }
            revision = remoteRevision;
            ChangeGate(parts[1] == "1", seconds);
            HasWon = parts[4] == "1";
            DeliveredCount = 0;
            for (int i = 0; i < CellCount; i++)
            {
                if (decoded[i] == 3) DeliveredCount++;
                cells[i].ApplyState(decoded[i], GetPlayer(decoded[i]));
            }
            if (reactor != null) reactor.SetCount(DeliveredCount);
            if (HasWon) ShowHint("MISIÓN COMPLETADA", 30f);
        }

        private void RefreshCells()
        {
            for (int i = 0; i < CellCount; i++)
                if (cells[i] != null && (cells[i].State == 1 || cells[i].State == 2))
                    cells[i].ApplyState(cells[i].State, GetPlayer(cells[i].State));
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
