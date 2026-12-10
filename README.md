# BlueyPixel Proyecto 3D

## Objetivo
Continuación en 3D de BlueyPixel. El jugador controla una bola que rueda por dos escenarios conectados: un prado con bloques de tierra y césped, y un desierto con cactus. Debe recoger todas las monedas esquivando obstáculos, algunos mortales, contra el reloj.

## Plataforma: PC Windows (64 bits)
Se controla con teclado y se ejecuta abriendo `Build/BlueyPixel3D.exe`, sin instalar nada. Ventana de 1280×720 redimensionable.

## Configuración clave
| Elemento | Decisión |
|---|---|
| Unity | 6000.2.3f1 |
| Pipeline | URP 3D (`PC_RPAsset` / `PC_Renderer`), materiales *URP/Lit*, luz direccional con sombras y **Skybox procedural** de cielo |
| Texturas | 128×128 generadas con ruido Perlin y filtro Bilinear (tierra, césped y cactus), aplicadas en el *Base Map* con Tiling |
| UI | Canvas (Screen Space Overlay + Canvas Scaler 1920×1080) con **TextMeshPro** |
| Input | Input System (`Keyboard.current`) |

### Carpetas
```
Assets/_Game/
  Scripts/    lógica (C#)          Prefabs/   Player, Coin, Pusher, SpinBar, Pillar
  Scenes/     MainMenu, Level1, GameOver
  Materials/  Textures/  Audio/  Physics/
  Editor/     GameBuilder.cs (generador del proyecto base y de los ajustes visuales)
```

## Cumplimiento de la rúbrica
| Requisito | Implementación |
|---|---|
| **A. Obstáculos 3D** | Muros perimetrales de 3 m. En el escenario 1: barreras y una plataforma elevada con diseño de **bloque de tierra con césped** (un hijo "Cesped" sin collider propio), más una barra giratoria (`SpinBar` + `Rotator`). En el escenario 2: **cactus** (prefab `Pillar`) y bloques móviles (`Pusher` + `MovingObstacle`, Rigidbody cinemático que empuja al jugador), que también aparecen en la pasarela. Todos tienen collider. La barra giratoria y los cactus son **mortales** (`DeadlyObstacle`): tocarlos es Game Over. |
| **B. Moneda 3D** | Cilindro delgado con material dorado, giro con el script `Rotator` y prefab `Coin` (trigger). |
| **C. UI con TextMeshPro** | Contador "Monedas: X / 10" en tiempo real, arriba a la izquierda, sobre un panel semitransparente. |
| **D. Victoria** | `GameManager` cuenta las monedas al iniciar. Al recogerlas todas, activa por código el panel "¡Ganaste! Monedas recolectadas: X" y detiene al jugador y el tiempo. |
| **E. Dos escenarios conectados** | Escenario 1 (pasto) → pasarela → Escenario 2 (arena). La **Puerta** (`Door`) bloquea el paso hasta recoger las 5 monedas del escenario 1 y luego baja. Es la misma escena, así que se mantienen la cámara (`CameraFollow`) y el control. |
| **F. Temporizador** | `GameTimer` suma `Time.deltaTime`, muestra "Tiempo: mm:ss" arriba a la derecha y se detiene al ganar o perder. |

## Game loop (evaluación anterior)
`MainMenu` → **Jugar** → `Level1` → ganar (panel de victoria con Reintentar/Menú) o caer al vacío (`KillZone`) → `GameOver` (muestra monedas y tiempo) → Reintentar / Menú.

## Física
- Bola con `Rigidbody` movida con `AddForce` y salto con impulso (`ForceMode.Impulse`). Detecta el suelo con `Physics.Raycast`.
- **Physic Material** `PlayerBall`: rebote 0.3 y fricción 0.6.
- Obstáculos cinemáticos que empujan a la bola, y triggers para monedas y zona de caída.

## Audio
Música de fondo en bucle, más efectos de salto, moneda, apertura de la puerta y clic de botón.

## Controles
| Acción | Tecla |
|---|---|
| Mover | WASD / Flechas |
| Saltar | Espacio |
| Menús | Mouse |

## Ejecución
- **Jugar:** `Build/BlueyPixel3D.exe`
- **Editar:** abrir `Project/` en Unity Hub (6000.2.3f1) y cargar `Assets/_Game/Scenes/MainMenu.unity`.

## Dependencias
Paquetes oficiales de Unity: URP, Input System, uGUI y TextMeshPro. Sin assets externos: los modelos son primitivas de Unity y los sonidos se generaron por código.

## Riesgos y mitigaciones
| Riesgo | Mitigación |
|---|---|
| Saltar sin parar en el aire | Raycast al suelo antes de permitir el salto |
| Pasar al escenario 2 sin completar el 1 | Puerta que se abre solo con 5 monedas |
| Ganar o perder dos veces | Bandera `gameEnded` en `GameManager` |
| Caer del mapa sin consecuencia | `KillZone` bajo el nivel |
| Obstáculos sin consecuencia (se podían ignorar) | Barra giratoria y pilares con `DeadlyObstacle` (`OnCollisionEnter` → `LoseGame`) |
| Contador de monedas desactualizado si se agregan más | El total se cuenta automáticamente con `FindObjectsByType<Coin>` |

## Uso de herramientas de IA
Usé un asistente de IA (Claude) durante todo el proyecto.

**Lo que hizo la IA:**
- Generó la base del juego: los scripts, las escenas, los prefabs, los materiales, la UI y los sonidos creados por código (`Editor/GameBuilder.cs`).
- Implementó los cambios que yo pedí, generó los builds y me explicó los conceptos para poder entender y defender el código.

**Lo que hice yo:**
- Elegí hacer el proyecto en 3D (en vez de extender el juego 2D) y mantener el nombre BlueyPixel.
- Probé el juego y decidí los cambios de diseño:
  - Muros más altos y un cielo de fondo; esto obligó a subir la cámara para que los muros no taparan la bola.
  - Que la barra giratoria y los pilares fueran mortales, para que los obstáculos tuvieran consecuencias.
  - Que los pilares del escenario 2 fueran cactus verdes con espinas negras.
  - Que los bloques del escenario 1 parecieran bloques de tierra con césped, con texturas suaves (no pixeladas) para que combinaran con el resto del mapa.
- Reporté que los cambios no se veían en Unity. Con eso se detectó que había dos copias del proyecto (Escritorio y OneDrive), y quedó una sola.
- Gestioné el repositorio en GitHub e hice los commits de cada cambio.

## Roles
Trabajo individual: Nicolás Espinoza.
