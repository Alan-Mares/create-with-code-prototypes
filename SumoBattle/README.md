# Sumo Battle — Prototipo 4 de Create with Code

Juego arcade de sumo en una isla flotante: empuja oleadas de enemigos fuera de la isla usando físicas, sin caerte tú.

## Qué se aprende

- **Mecánicas de gameplay:** empujar enemigos con fuerzas e impulsos (`Rigidbody.AddForce`, `ForceMode.Impulse`).
- **Fuerzas y físicas:** movimiento del jugador relativo a un punto focal (`Focal Point`) y persecución de los enemigos hacia el jugador.
- **Oleadas:** el `SpawnManager` genera una oleada más grande cada vez que derrotas a todos los enemigos.
- **Powerups:** recoger un objeto activa un efecto temporal de 7 segundos (con corrutina) que multiplica la fuerza de empuje, con un indicador visual bajo el jugador.
- **Cámara orbital:** la cámara gira alrededor de la isla con el input horizontal.

## Controles

| Tecla | Acción |
|---|---|
| W / S o flecha arriba / abajo | Moverse hacia adelante / atrás (en la dirección de la cámara) |
| A / D o flecha izquierda / derecha | Girar la cámara alrededor de la isla |
| Chocar con un enemigo teniendo el powerup | Lanzarlo fuera de la isla |

## Archivos incluidos

- `Scripts/PlayerController.cs` — Movimiento con fuerzas, powerup de 7 segundos, empuje con impulso al chocar con un enemigo e indicador de powerup.
- `Scripts/Enemy.cs` — Persigue al jugador con `AddForce` y se destruye al caer por debajo de `y = -10`.
- `Scripts/SpawnManager.cs` — Genera oleadas de enemigos en posiciones aleatorias y un powerup al completar cada oleada.
- `Scripts/RotateCamera.cs` — Gira el `Focal Point` (y con él la cámara) con el input horizontal.
- `SETUP.md` — Guía paso a paso en español para montar la escena en Unity 6 solo con primitivas.

## Cómo empezar

Sigue `SETUP.md`: crea la isla (cilindro), el jugador (esfera), los prefabs de enemigo (esfera roja) y powerup (esfera amarilla con trigger), el `Focal Point` con la cámara como hija y el `Spawn Manager`. Pulsa Play y derriba a todos los enemigos sin caerte de la isla.
