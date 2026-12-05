# Run and Jump — Prototipo 3 de Create with Code

Runner infinito en vista lateral: corre, salta obstáculos a tiempo y no choques.

## Qué se aprende

- **Sonido**: reproducir clips con `AudioSource.PlayOneShot` (salto y choque).
- **Animación**: controlar un `Animator` con triggers (`Jump_trig`) y parámetros de muerte (`Death_b`, `DeathType_int`). El código comprueba que el Animator exista, así que funciona también sin él.
- **Efectos**: partículas de polvo al correr/aterrizar y de explosión al chocar, con `ParticleSystem.Play()` y `Stop()`.
- **Física**: modificar la gravedad con `Physics.gravity *= gravityModifier` y saltar con `Rigidbody.AddForce` en modo `Impulse`.
- **Spawning y movimiento**: generar obstáculos con `InvokeRepeating`, moverlos a la izquierda y destruirlos fuera de pantalla.
- **Fondo infinito**: repetir el fondo con `RepeatBackground` usando el tamaño de su `BoxCollider`.

## Controles

- **Espacio**: saltar. Solo funciona si el jugador está en el suelo.

## Cómo se juega

1. Los obstáculos aparecen cada 2 segundos desde la derecha y se mueven hacia la izquierda.
2. Salta con Espacio para esquivarlos.
3. Si chocas con un obstáculo, es Game Over: se detienen el fondo y los obstáculos, y se reproducen la explosión y el sonido de choque (si están asignados).

## Archivos incluidos

```
RunAndJump/
├── README.md
├── SETUP.md
└── Scripts/
    ├── PlayerController.cs   # Salto, gravedad, suelo/obstáculo, partículas y sonidos
    ├── SpawnManager.cs       # Genera obstáculos en (25, 0, 0) cada 2 s si no hay Game Over
    ├── MoveLeft.cs           # Mueve obstáculos (15) y fondo (30) a la izquierda; destruye obstáculos en x < -15
    └── RepeatBackground.cs   # Repite el fondo cuando x < startPos.x - repeatWidth
```

## Montaje

Sigue `SETUP.md`: crea la escena solo con primitivas (plano de suelo, cubo/esfera para el jugador, cubo para el obstáculo, plano de fondo), asigna los tags `Ground`, `Obstacle` y `Background`, y arrastra los scripts a sus objetos. Las partículas y los sonidos son opcionales: el código tiene comprobaciones de nulo y el juego funciona sin asignarlos.

Requiere **Unity 6**. Solo usa `UnityEngine`, sin paquetes externos.
