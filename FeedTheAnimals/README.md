# Feed the Animals

Prototipo 2 de 5 de **Unity Learn — Create with Code**.

Juego top-down en el que controlas a un jugador en la parte inferior de la pantalla y lanzas comida a los animales que corren hacia ti. Si un animal te pasa, es Game Over.

## Qué se aprende

- **Gameplay básico:** mover al jugador y disparar proyectiles.
- **Spawning:** generar enemigos aleatorios en intervalos regulares con `InvokeRepeating`.
- **Colisiones:** detectar choques con colliders en modo Trigger (`OnTriggerEnter`) y destruir los dos objetos.
- **Destrucción fuera de límites:** limpiar proyectiles y enemigos que salen de la pantalla y detectar el Game Over.

## Controles

- **← → o A / D:** mover al jugador.
- **Espacio:** lanzar comida.

## Archivos incluidos

- `Scripts/PlayerController.cs` — Movimiento izquierda/derecha (velocidad 15, límite X de -10 a 10) y disparo de comida con Espacio.
- `Scripts/SpawnManager.cs` — Genera un animal aleatorio en X entre -10 y 10, en Z = 20, cada 1.5 segundos (retraso inicial de 2 s).
- `Scripts/MoveForward.cs` — Mueve un objeto hacia adelante (velocidad 10).
- `Scripts/DestroyOutOfBounds.cs` — Destruye la comida si Z > 30; destruye al animal si Z < -10 y escribe "Game Over!" en la consola.
- `Scripts/DetectCollisions.cs` — Al chocar, destruye la comida y el animal.
- `SETUP.md` — Guía paso a paso en español para montar la escena en Unity 6 solo con primitivas.
