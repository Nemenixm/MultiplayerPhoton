using Photon.Pun;
using UnityEngine;

namespace ReactorDuo
{
    [RequireComponent(typeof(PhotonView), typeof(PlayerCharacter), typeof(Rigidbody2D))]
    public class PhotonPlayerSync : MonoBehaviourPun, IPunObservable, IPunInstantiateMagicCallback
    {
        private Rigidbody2D rb;
        private Vector2 targetPosition;
        private bool gotFirstPacket;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            targetPosition = transform.position;
        }

        public void OnPhotonInstantiate(PhotonMessageInfo info)
        {
            object[] data = photonView.InstantiationData;
            if (data == null || data.Length == 0 || !(data[0] is int slot))
            {
                Debug.LogError("[Photon] Falta el slot del jugador en InstantiationData.");
                return;
            }

            Vector2 spawn = slot == 1
                ? new Vector2(-7.3f, -3.18f)
                : new Vector2(7.4f, -3.18f);
            PlayerCharacter character = GetComponent<PlayerCharacter>();
            character.Configure(slot, photonView.IsMine, spawn);
            targetPosition = spawn;
            if (GameDirector.Instance != null)
                GameDirector.Instance.RegisterPlayer(slot, character);
            else
                Debug.LogError("[Photon] GameDirector no existe al instanciar el jugador.");
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext((Vector2)transform.position);
            }
            else
            {
                targetPosition = (Vector2)stream.ReceiveNext();
                gotFirstPacket = true;
            }
        }

        private void FixedUpdate()
        {
            if (photonView.IsMine || !gotFirstPacket || rb == null) return;
            if (Vector2.Distance(rb.position, targetPosition) > 2.5f)
                rb.position = targetPosition; 
            else
                rb.MovePosition(Vector2.Lerp(rb.position, targetPosition,
                    Mathf.Clamp01(15f * Time.fixedDeltaTime)));
        }
    }
}
