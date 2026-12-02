# Guía de implementación — Photon PUN 2

## Objetivo de la evaluación

Debes demostrar que dos instancias del juego ven:

- **J1 y J2** moviéndose y saltando con su posición actualizada a través de la red.
- **Una sola barrera lógica:** pulsar la palanca en el ordenador A abre la misma barrera en B y viceversa. El temporizador también debe coincidir.
- **Las baterías:** cuando se recoge o deposita una batería, desaparece/se transporta/se marca como entregada en ambos ordenadores.
- **La victoria:** se activa en ambos clientes cuando hay cuatro entregas.

### PASO 1: instalar Photon y crear sala

1. Importa *PUN 2 - FREE* desde la Asset Store o el paquete oficial de tu curso.
2. Configura tu `App ID` en el asistente de Photon.
3. Programa un controlador de conexión (habitualmente `MonoBehaviourPunCallbacks`), conectando con `PhotonNetwork.ConnectUsingSettings()` y creando/uniéndose a una sala con `RoomOptions { MaxPlayers = 2 }`.
4. Al entrar en sala, selecciona un slot estable (1 o 2). No confundas el número de actor de Photon con un slot, especialmente después de que alguien salga y entre: acuerda/almacena el slot en propiedades del jugador/sala.

### PASO 2: desactivar los dos jugadores locales

En la escena `Assets/Scenes/ReactorDuo.unity`, selecciona `REACTOR DUO - Game Bootstrap` y desmarca `Demo Local` en el Inspector.

Esto mantiene **todo el mundo, las baterías, la máquina y el HUD**, pero **ya no genera los dos robots de demostración**. Tu controlador Photon debe generar uno por cliente.

### PASO 3: jugador de red

Abre `Assets/Resources/Player.prefab` (el editor lo crea automáticamente). Añade:

- `PhotonView`.
- Un componente que sincronice `Transform` (por ejemplo `PhotonTransformViewClassic` o tu propio `IPunObservable`). Asígnalo a `Observed Components` si corresponde.
- Tu script de inicialización del prefab de red.

Cuando un jugador entra:

```csharp
// CÓDIGO ORIENTATIVO; se ejecuta dentro de tu gestor Photon:
Vector2 spawn = slot == 1 ? new Vector2(-7.3f, -3.18f)
                          : new Vector2(7.4f, -3.18f);
GameObject go = PhotonNetwork.Instantiate("Player", spawn, Quaternion.identity,
                                          0, new object[] { slot });
```

En **cada cliente**, al aparecer **cada prefab** (local o remoto), lee su slot de `InstantiationData` y registra:

```csharp
PhotonView view = GetComponent<PhotonView>();
int slot = (int)view.InstantiationData[0];
Vector2 spawn = slot == 1 ? new Vector2(-7.3f, -3.18f)
                          : new Vector2(7.4f, -3.18f);
PlayerCharacter character = GetComponent<PlayerCharacter>();
character.Configure(slot, view.IsMine, spawn);
GameDirector.Instance.RegisterPlayer(slot, character);
```

> Importante: `GameDirector.Instance` no estará disponible si el prefab se crea antes de que termine `GameBootstrap.Start`. Espera al evento `GameBootstrap.WorldReady` o registra cuando el `GameDirector` exista. Para la sincronización de un remoto, evita que su Rigidbody2D simule control local (el método `Configure` ya deja el remoto cinemático).

### PASO 4: autoridad de la máquina y baterías

En `GameDirector.cs` están preparados cuatro puntos para conectarte:

| API / evento | Qué debes hacer |
|:--|:--|
| `ConfigureNetworkMode(true, PhotonNetwork.IsMasterClient)` | Seleccionar quién decide los cambios |
| `InteractionRequested += ...` | Enviar la interacción al MasterClient (RPC / RaiseEvent) |
| `AuthorityInteract(playerIndex)` | Ejecutar las reglas **solo en el MasterClient** después de validar el emisor |
| `StateChanged += ...` | Publicar el estado compartido a los demás clientes |
| `ApplyRemoteState(packet)` | Aplicar en clientes la actualización recibida |
| `ExportState()` | Obtener una instantánea completa, incluso para un jugador recién llegado |

Un esquema de RPC (fragmento de ejemplo, NO es un script ya integrado):

```csharp
// Desde el objeto PhotonBridge, que tendrá un PhotonView de escena:
void EnMundoPreparado(GameDirector game)
{
    this.game = game;
    game.ConfigureNetworkMode(true, PhotonNetwork.IsMasterClient);
    game.InteractionRequested += PedirInteraccion;
    game.StateChanged += PublicarEstado;
}

void PedirInteraccion(int slot)
{
    photonView.RPC(nameof(SolicitudRPC), RpcTarget.MasterClient, slot);
}

[PunRPC]
void SolicitudRPC(int slot, PhotonMessageInfo info)
{
    if (!PhotonNetwork.IsMasterClient) return;
    // OBLIGATORIO: comprobar que info.Sender realmente tiene asignado este slot.
    game.AuthorityInteract(slot);
}

void PublicarEstado(string paquete)
{
    if (PhotonNetwork.IsMasterClient)
        photonView.RPC(nameof(EstadoRPC), RpcTarget.Others, paquete);
    // Guarda también el paquete en las propiedades de la sala para nuevos jugadores,
    // o reconstruye el estado al entrar desde el MasterClient.
}

[PunRPC]
void EstadoRPC(string paquete)
{
    if (!PhotonNetwork.IsMasterClient)
        game.ApplyRemoteState(paquete);
}
```

Este fragmento **no crea la sala, ni el PhotonView, ni resuelve el slot**, y no está añadido como archivo `.cs`: tiene que formar parte de tu implementación evaluable. Los nombres `[PunRPC]`, `PhotonMessageInfo`, `RpcTarget`, `photonView` requieren `using Photon.Pun;`.

**La interacción nunca debe ejecutarse de forma independiente en los dos clientes.** Si ambos ejecutan `AuthorityInteract`, podrían recoger la misma batería dos veces.

### PASO 5: sincronización persistente

`ExportState()` produce un texto con la forma:

```text
revision|barreraAbierta|segundosRestantes|estadoBat0,estadoBat1,estadoBat2,estadoBat3|victoria
```

Estados de batería:

- `0` = disponible.
- `1` = transportada por J1.
- `2` = transportada por J2.
- `3` = entregada.

Cuando cambia algo, `StateChanged` emite la instantánea. Mientras la puerta está abierta, el Master también emite una actualización cada 0,5 s para reajustar el contador de la barrera.

Para entradas tardías, mantén la última instantánea en **Custom Properties de la sala** o envía una instantánea nueva desde Master al nuevo cliente. Si guardas el estado únicamente al pulsar una tecla, un jugador que entra tarde podría ver la barrera cerrada cuando está abierta. Para mayor precisión, se puede almacenar en Photon el tiempo de cierre basado en `PhotonNetwork.Time` en lugar del contador local.

**Orden recomendado de eventos:** crear mundo → unirse a sala → recibir snapshot actual → crear/registrar jugadores → activar input. Si recibes un snapshot mientras un avatar todavía no existe, `RegisterPlayer` vinculará después la batería que lleve ese avatar.

### PASO 6: reinicio en red

`R` reinicia únicamente el modo local. En red, añade un botón de reinicio que haga una **petición al Master**, el Master llama `game.ResetState()` y todos reciben el nuevo snapshot.

### PASO 7: prueba final con dos ventanas

1. Abre dos instancias (una build y el editor, o dos builds).
2. Haz que ambos clientes se unan a la misma sala.
3. Comprueba que A solo controla J1 y B solo controla J2.
4. Mueve y salta en A; B debe ver el movimiento. Repite al revés.
5. Activa la palanca en A; ambas puertas deben abrirse y cerrarse juntas.
6. Recoge una batería en B; debe verse transportada en A.
7. Deposita las 4 y comprueba que ambas pantallas muestran la victoria.
8. Comprueba el estado cuando se conecta un jugador después de iniciar la partida.

## Referencias oficiales

- Photon PUN 2, introducción: https://doc.photonengine.com/pun/current/getting-started/pun-intro/
- Instanciación en red: https://doc.photonengine.com/pun/current/gameplay/instantiation
- Sincronización de estado: https://doc.photonengine.com/pun/current/gameplay/synchronization-and-state
- Autoridad y ownership: https://doc.photonengine.com/pun/current/gameplay/ownershipandcontrol
- Eventos/RPC: https://doc.photonengine.com/pun/current/gameplay/rpcsandraiseevent
