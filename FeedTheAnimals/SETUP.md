# Feed the Animals — Guía de montaje en Unity 6

Prototipo 2 de *Create with Code*. Solo se usan primitivas de Unity, no hace falta descargar modelos ni texturas.

## 1. Crear el proyecto

1. Abre **Unity Hub > New project**.
2. Plantilla: **3D (Core)**.
3. Nombre: `FeedTheAnimals`.
4. Versión: **Unity 6**.
5. Copia la carpeta `Scripts/` de este prototipo dentro de `Assets/` en el proyecto.
6. Espera a que Unity compile los scripts sin errores.

## 2. Escena base

### Suelo — `Ground`
- **GameObject > 3D Object > Plane**.
- Nombre: `Ground`.
- **Transform:** Position `(0, 0, 5)`, Rotation `(0, 0, 0)`, Scale `(2, 1, 3)`.
- Color opcional: verde (crea un Material verde y arrástralo al Plane).

### Cámara — `Main Camera`
- **Transform:** Position `(0, 15, -10)`, Rotation `(50, 0, 0)`.
- Así se ve el campo completo, del jugador (z = 0) hasta donde aparecen los animales (z = 20).

### Luz
- Deja la **Directional Light** que viene por defecto en la escena.

## 3. Jugador — `Player`

1. **GameObject > 3D Object > Capsule**.
2. Nombre: `Player`.
3. **Transform:** Position `(0, 1, 0)`, Rotation `(0, 0, 0)`, Scale `(1, 1, 1)`.
4. Color opcional: azul (Material azul).
5. Añade el componente **PlayerController** (Add Component > PlayerController).
6. Valores del script:
   - **Speed:** `15`
   - **X Range:** `10`
   - **Projectile Prefab:** se asigna en el paso 5, después de crear el prefab de comida.

> El jugador no necesita Rigidbody. Su Capsule Collider puede quedar con **Is Trigger desactivado**.

## 4. Comida (prefab) — `Food`

1. **GameObject > 3D Object > Sphere**.
2. Nombre: `Food`.
3. **Transform:** Position `(0, 1, 1)`, Scale `(0.5, 0.5, 0.5)`.
4. Color opcional: amarillo o naranja (Material).
5. Componentes:
   - **Sphere Collider:** marca **Is Trigger**.
   - **Rigidbody:** desmarca **Use Gravity**, marca **Is Kinematic**.
   - **MoveForward:** Speed `10`.
   - **DestroyOutOfBounds:** sin valores que cambiar (Top Bound 30, Lower Bound -10).
   - **DetectCollisions:** sin valores que cambiar.
6. Arrastra `Food` desde la Hierarchy a la carpeta `Assets/` (o a `Assets/Prefabs/`) para convertirlo en prefab.
7. Borra el `Food` que quedó en la escena.
8. Vuelve al `Player`, y en **PlayerController > Projectile Prefab** arrastra el prefab `Food`.

## 5. Animales (3 prefabs)

Crea los tres de la misma forma: haz el objeto en la escena, añade los componentes, conviértelo en prefab y bórralo de la escena.

### Animal 1 — `Animal_Box` (rojo)
- **GameObject > 3D Object > Cube**.
- **Transform:** Position `(0, 0.5, 20)`, Rotation `(0, 180, 0)`, Scale `(1, 1, 1.5)`.
- Color: rojo.

### Animal 2 — `Animal_Sphere` (verde)
- **GameObject > 3D Object > Sphere**.
- **Transform:** Position `(0, 0.6, 20)`, Rotation `(0, 180, 0)`, Scale `(1.2, 1.2, 1.2)`.
- Color: verde.

### Animal 3 — `Animal_Capsule` (marrón / naranja)
- **GameObject > 3D Object > Capsule**.
- **Transform:** Position `(0, 1, 20)`, Rotation `(0, 180, 0)`, Scale `(1, 1, 1)`.
- Color: marrón o naranja.

> La rotación **Y = 180** es importante: hace que `MoveForward` mueva al animal hacia el jugador (hacia -Z), en vez de alejarse.

Componentes en cada animal (los mismos en los 3):
- **Collider** (Box Collider / Sphere Collider / Capsule Collider según la forma): marca **Is Trigger**.
- **Rigidbody:** desmarca **Use Gravity**, marca **Is Kinematic**.
- **MoveForward:** Speed `10`.
- **DestroyOutOfBounds:** sin valores que cambiar.
- **DetectCollisions:** sin valores que cambiar.

## 6. Generador de animales — `SpawnManager`

1. **GameObject > Create Empty**.
2. Nombre: `SpawnManager`.
3. **Transform:** Position `(0, 0, 0)`.
4. Añade el componente **SpawnManager** (Add Component > SpawnManager).
5. En el Inspector, en **Animal Prefabs**, pon **Size: 3** y arrastra los 3 prefabs de animales:
   - Element 0: `Animal_Box`
   - Element 1: `Animal_Sphere`
   - Element 2: `Animal_Capsule`
6. Los valores ya están en el código y no hay que cambiarlos: aparece un animal aleatorio en X entre -10 y 10, en Z = 20, con un retraso inicial de 2 segundos y luego cada 1.5 segundos.

## 7. Probar

1. Pulsa **Play**.
2. Mueve al jugador con **← →** o **A / D**.
3. Dispara comida con **Espacio**.
4. Cuando la comida toca a un animal, los dos desaparecen.
5. Si un animal llega a Z = -10 (pasa al jugador), aparece **"Game Over!"** en la Consola y ese animal se destruye.

## 8. Si algo no funciona

| Problema | Revisa |
|---|---|
| La comida atraviesa al animal y no pasa nada | El Collider de la comida **y** el del animal deben tener **Is Trigger** activado |
| Tampoco hay colisión con Is Trigger activado | La comida y el animal necesitan **Rigidbody** con **Is Kinematic** activado y **Use Gravity** desactivado |
| Los animales se alejan en vez de acercarse | El prefab del animal debe tener **Rotation Y = 180** |
| El jugador se sale de la pantalla | En PlayerController, **X Range** debe ser `10` |
| No aparece ningún animal | En SpawnManager, **Animal Prefabs** debe tener los 3 prefabs asignados |
| La comida cae al suelo | En el Rigidbody de la comida, **Use Gravity** debe estar desactivado |
