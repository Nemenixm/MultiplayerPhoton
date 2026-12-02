# Checklist de entrega para la práctica

## Juego base — terminado en este ZIP

- [x] Unity 2D y escena principal.
- [x] Dos personajes diferentes.
- [x] Controles y salto.
- [x] Interacción con cuatro objetos.
- [x] Máquina compartida con palanca.
- [x] Barrera que bloquea el paso y se abre temporalmente.
- [x] Condición de victoria y reinicio local.
- [x] UI y efectos de sonido.
- [x] Métodos que separan lógica y replicación de red.

## Multiplayer Photon — trabajo por hacer

- [ ] Importar PUN 2 y configurar App ID.
- [ ] Crear/unirse a sala de hasta dos jugadores.
- [ ] Desactivar `demoLocal`.
- [ ] Agregar PhotonView y sync de transform a `Player.prefab`.
- [ ] Instanciar un único jugador local por cliente.
- [ ] Enviar/recibir posición y animación básica remota.
- [ ] El Master procesa interacciones de ambos jugadores.
- [ ] Sincronizar apertura/cierre/tiempo de barrera.
- [ ] Sincronizar recogida/transporte/entrega de baterías.
- [ ] Enviar estado inicial de la sala a quien se conecta.
- [ ] Sincronizar victoria (y reinicio, si se implementa en red).
- [ ] Grabar vídeo de dos instancias funcionando a la vez.

## Guion breve para el vídeo de evaluación

1. Mostrar la sala de dos jugadores (ambos conectados).
2. Mover cada personaje desde su ordenador.
3. Pulsar la palanca desde el primer cliente y enseñar que la barrera se abre en los dos.
4. Cruzar, recoger una batería y depositarla; enseñar que ambos ven el mismo progreso.
5. Completar las 4 baterías y mostrar la victoria sincronizada.
