# Driving Simulator — Guía de armado en Unity 6

Arma este prototipo desde cero, solo con primitivas de Unity. No necesitas descargar ningún asset externo.

## 1. Crear el proyecto

1. Abre **Unity Hub**.
2. Pulsa **New project**.
3. Elige la plantilla **3D (Built-In Render Pipeline)**.
4. Nombre del proyecto: `DrivingSimulator`.
5. Pulsa **Create project** y espera a que se abra el Editor.

## 2. Copiar los scripts

1. En tu computadora, abre la carpeta de este prototipo.
2. Copia la carpeta `Scripts` dentro de la carpeta `Assets` de tu proyecto de Unity.
3. En Unity, en la ventana **Project**, verifica que aparezcan `PlayerController.cs` y `FollowPlayer.cs` dentro de `Assets > Scripts`.

## 3. Crear el suelo y la carretera

1. En la ventana **Hierarchy**, pulsa clic derecho > **3D Object > Plane**.
   - Nombre: `Ground`
   - En el **Inspector**, en **Transform**, pon **Scale: X = 10, Y = 1, Z = 30**.
   - Así tendrás un suelo largo para manejar.
2. Pulsa clic derecho en **Hierarchy** > **3D Object > Cube**.
   - Nombre: `Road`
   - En **Transform**, pon **Position: X = 0, Y = 0.01, Z = 0** y **Scale: X = 4, Y = 0.02, Z = 60**.
   - La carretera queda un poco por encima del suelo para que no parpadee.

## 4. Crear el carro con cubos

1. Pulsa clic derecho en **Hierarchy** > **Create Empty**.
   - Nombre: `Vehicle`
   - En **Transform**, pon **Position: X = 0, Y = 0.5, Z = 0**.
2. Con `Vehicle` seleccionado, pulsa clic derecho sobre él en **Hierarchy** > **3D Object > Cube**.
   - Nombre: `Body`
   - En **Transform**, pon **Position: X = 0, Y = 0.5, Z = 0** y **Scale: X = 2, Y = 0.5, Z = 4**.
   - Este cubo es el cuerpo del carro.
3. Con `Vehicle` seleccionado, crea otro cubo hijo: clic derecho sobre `Vehicle` > **3D Object > Cube**.
   - Nombre: `Cabin`
   - En **Transform**, pon **Position: X = 0, Y = 1, Z = -0.5** y **Scale: X = 1.5, Y = 0.5, Z = 2**.
   - Este cubo es la cabina del carro.

## 5. Agregar el script del carro

1. Selecciona el objeto `Vehicle` en **Hierarchy**.
2. En el **Inspector**, pulsa **Add Component**.
3. Escribe `PlayerController` y selecciónalo.
4. Verifica los valores en el componente:
   - **Speed: 20**
   - **Turn Speed: 45**

## 6. Configurar la cámara

1. Selecciona la **Main Camera** en **Hierarchy**.
2. En el **Inspector**, en **Transform**, pon **Position: X = 0, Y = 5, Z = -7** y **Rotation: X = 15, Y = 0, Z = 0**.
3. Con la **Main Camera** seleccionada, pulsa **Add Component**, escribe `FollowPlayer` y selecciónalo.
4. En el componente **Follow Player**, arrastra el objeto `Vehicle` desde **Hierarchy** hasta el campo **Player**.

## 7. Crear obstáculos (opcional, recomendado)

1. Pulsa clic derecho en **Hierarchy** > **3D Object > Cube**.
   - Nombre: `Obstacle`
   - En **Transform**, pon **Position: X = 1, Y = 0.5, Z = 15** y **Scale: X = 1, Y = 1, Z = 1**.
2. Duplica el obstáculo con **Ctrl + D** (o **Cmd + D** en Mac) y cambia la posición Z a `25` y la X a `-1`.
3. Repite para poner varios obstáculos a lo largo de la carretera.

## 8. Jugar

1. Pulsa el botón **Play** en la parte superior del Editor.
2. Usa **WASD** o las **flechas** para manejar el carro por la carretera y esquivar los obstáculos.
3. Pulsa **Play** de nuevo para detener el juego.

## Resumen de objetos

| GameObject | Componentes | Valores |
| --- | --- | --- |
| Ground | Transform | Scale: (10, 1, 30) |
| Road | Transform | Position: (0, 0.01, 0), Scale: (4, 0.02, 60) |
| Vehicle | PlayerController | Speed: 20, Turn Speed: 45 |
| Vehicle > Body | Transform | Position: (0, 0.5, 0), Scale: (2, 0.5, 4) |
| Vehicle > Cabin | Transform | Position: (0, 1, -0.5), Scale: (1.5, 0.5, 2) |
| Main Camera | FollowPlayer | Player: Vehicle, Position: (0, 5, -7) |
| Obstacle | Transform | Position: (1, 0.5, 15), Scale: (1, 1, 1) |
