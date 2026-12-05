# Driving Simulator — Prototipo 1 de Create with Code

Prototipo de la Unidad 1 del curso Create with Code de Unity Learn.

## Qué aprendes

Movimiento básico del jugador: leer la entrada del teclado con `Input.GetAxis`, mover un objeto con `transform.Translate`, girarlo con `transform.Rotate` y usar `Time.deltaTime` para que el movimiento sea independiente de los fotogramas por segundo. También aprendes a hacer que la cámara siga al jugador con `LateUpdate`.

## Controles

- **W / flecha arriba:** avanzar
- **S / flecha abajo:** retroceder
- **A / flecha izquierda:** girar a la izquierda
- **D / flecha derecha:** girar a la derecha

## Archivos incluidos

- `Scripts/PlayerController.cs` — mueve y gira el carro.
- `Scripts/FollowPlayer.cs` — hace que la cámara siga al carro.
- `SETUP.md` — pasos para armar la escena en Unity 6 desde cero, solo con primitivas.

## Cómo usarlo

Sigue los pasos de `SETUP.md` para crear la escena en Unity 6, copia la carpeta `Scripts` dentro de la carpeta `Assets` de tu proyecto y presiona Play.
