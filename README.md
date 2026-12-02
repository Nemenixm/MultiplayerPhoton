# REACTOR DÚO — Proyecto completo de Unity 2D

**Estado del proyecto:** juego en local terminado; **multijugador con Photon PUN 2 pendiente a propósito**, para que puedas realizar esa parte de la práctica.

En vez de dinosaurios y una máquina, hay **dos robots y una máquina compartida**. Los jugadores recogen 4 baterías y las entregan en el reactor de la izquierda. La palanca central abre una barrera durante 12 segundos; ambos jugadores dependen de ella para cruzar y completar la misión.

## 1. Cómo abrir y jugar (sin instalar Photon)

1. Descomprime el ZIP.
2. Abre **Unity Hub → Add project from disk / Añadir proyecto desde disco** y selecciona la carpeta `ReactorDuo_Unity`.
3. Usa **Unity 2022.3 LTS o posterior**. El proyecto está configurado para **2022.3.22f1**; Unity puede solicitar actualizarlo si tienes una versión más nueva.
4. Espera a que Unity importe y compile los scripts.
5. Abre **Assets/Scenes/ReactorDuo.unity**.
6. Pulsa **Play** y selecciona resolución **16:9** en la vista Game, si es posible.

El mundo 2D, los robots, la máquina, las plataformas, la interfaz y los sonidos se crean al comenzar la escena mediante `GameBootstrap.cs`. **Esto es intencional**: no requiere assets externos, paquetes de pago ni montar objetos a mano. Si la vista *Scene* parece vacía antes de Play, es normal. La vista *Game* durante Play es el juego.

Al importar el proyecto, el editor también genera `Assets/Resources/Player.prefab` si no existe. Si por algún motivo no aparece, usa el menú **Reactor Duo → Crear prefab Player para Photon (si falta)**.

> ⚠️ **No he podido ejecutar Unity Editor en este entorno**, así que he preparado los archivos y comprobado su estructura, pero tendrás que validar la importación y Play en tu instalación de Unity.

## 2. Controles y objetivo

| Acción | Jugador 1 (turquesa) | Jugador 2 (coral) |
|:--|:--|:--|
| Moverse | `A` / `D` | `←` / `→` |
| Saltar | `W` | `↑` |
| Interactuar | `F` | `Shift derecho` o `Enter` |
| Reiniciar partida local | `R` | `R` |

- Acércate a un **cristal dorado** y pulsa interactuar para cogerlo.
- Solo puedes cargar **una batería a la vez**.
- Lleva la batería al **reactor de la izquierda** y pulsa interactuar para depositarla.
- La **palanca**, junto a la barrera, abre/cierra la puerta compartida. Si está abierta, se cierra automáticamente después de **12 segundos**.
- Algunos cristales se encuentran en **plataformas elevadas**, así que tendrás que saltar.
- La partida se gana al depositar las **cuatro baterías**.

## 3. Qué partes están terminadas

- Dos personajes completamente controlables en local, con movimiento, salto, gravedad, colisiones, animaciones y colores distintos.
- Escenario 2D con límites y plataformas.
- Cuatro baterías recogibles y transportables.
- Reactor que recibe las baterías y muestra su progreso.
- Palanca y barrera física que se abre/cierra con temporizador.
- HUD con controles, progreso, mensajes y pantalla de victoria.
- Sonidos retro generados por código.
- Reinicio local.
- API organizada para recibir y aplicar estados compartidos desde Photon.
- Prefab del jugador en `Resources` para utilizar `PhotonNetwork.Instantiate`.

**No está hecho:** conexión a Photon, salas, instanciación de jugadores de red, `PhotonView` de los robots ni transmisión real de los estados. Eso es exactamente el trabajo que queda.

## 4. La parte que te toca: Photon

Lee **`Documentacion/GUIA_PHOTON.md`**. Está estructurada en los pasos exactos:

1. Importar **Photon PUN 2** y configurar su App ID.
2. Crear una sala de **máximo 2 jugadores**.
3. Pasar el `GameBootstrap` de `demoLocal = true` a `false`.
4. Añadir `PhotonView` y sincronización de posición al prefab `Resources/Player.prefab`.
5. Instanciar un jugador por cliente (turquesa o coral), asignando `PlayerIndex=1/2` y habilitando el teclado solo para el propietario (`PhotonView.IsMine`).
6. Enviar las solicitudes de interacción al **MasterClient**.
7. Sincronizar el **estado de la palanca/barrera, las 4 baterías, el progreso y la victoria** aplicando `ExportState()`/`ApplyRemoteState()`; mantener el estado inicial para quien entra tarde.
8. Probar con dos ejecutables / editor y build.

## 5. Archivos clave

| Archivo | Función |
|:--|:--|
| `Assets/Scenes/ReactorDuo.unity` | Escena principal, lista para Play |
| `Assets/Scripts/GameBootstrap.cs` | Construye y presenta el juego |
| `Assets/Scripts/PlayerCharacter.cs` | Movimiento, salto, input y `Configure(...)` |
| `Assets/Scripts/GameDirector.cs` | **Estados compartidos y puntos de conexión con Photon** |
| `Assets/Scripts/GateAndMachines.cs` | Palanca, barrera y reactor |
| `Assets/Scripts/EnergyCell.cs` | Cada batería y su estado |
| `Assets/Scripts/GameHUD.cs` | Interfaz |
| `Assets/Scripts/Art2D.cs` | Gráficos generados por código |
| `Assets/Editor/AutoCreatePlayerPrefab.cs` | Generador del prefab para Photon |

## 6. Cómo explicarlo al profesor

> «He creado un videojuego 2D cooperativo para dos jugadores. Cada uno controla un personaje de manera independiente. La mecánica compartida es una máquina con palanca que controla una barrera temporizada. Además, sincronizaré la recogida, el transporte y la entrega de baterías al reactor, y el estado de victoria. Así cubro la sincronización de personajes y de una mecánica adicional, como se solicita».

## 7. Nota técnica

Este proyecto usa la **entrada clásica de Unity** (`Input.GetKey`). Si tu versión del editor tiene habilitado **solo** el New Input System, cambia **Edit → Project Settings → Player → Active Input Handling** a `Both` o `Input Manager (Old)` y reinicia el editor.

Photon PUN 2 no viene dentro del ZIP porque requiere importarlo y asociar tu propia App ID. El juego local no depende de Photon, así que puede compilar y ejecutarse antes de instalarlo.
