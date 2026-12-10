# BlueyPixel 3D — Proyecto 3D: Interacción Avanzada, UI, Escenarios y Mecánicas Complejas

## Objetivo
Continuación en 3D de BlueyPixel (evaluación anterior). El jugador controla una bola que rueda por dos escenarios conectados. Recoge todas las monedas mientras esquiva barreras, una barra giratoria y bloques que empujan, todo contra el reloj.

## Plataforma: PC Windows (64 bits)
Se controla con teclado y se ejecuta abriendo `Build/BlueyPixel3D.exe`, sin instalar nada. Ventana de 1280×720 redimensionable.

## Configuración clave
| Elemento | Decisión |
|---|---|
| Unity | 6000.2.3f1 |
| Pipeline | URP 3D (`PC_RPAsset` / `PC_Renderer`), materiales *URP/Lit*, luz direccional con sombras y **Skybox procedural** de cielo |
| UI | Canvas (Screen Space Overlay + Canvas Scaler 1920×1080) con **TextMeshPro** |
| Input | Input System (`Keyboard.current`) |

### Carpetas
```
Assets/_Game/
  Scripts/    lógica (C#)          Prefabs/   Player, Coin, Pusher, SpinBar, Pillar
  Scenes/     MainMenu, Level1, GameOver
  Materials/  Audio/  Physics/     Editor/    GameBuilder.cs (generador del proyecto base)
```

## Cumplimiento de la rúbrica
| Requisito | Implementación |
|---|---|
| **A. Obstáculos 3D** | Barreras y muros de 3 m de alto (cubos con material), plataforma elevada, barra giratoria (`SpinBar` + `Rotator`), pilares, bloques móviles (`Pusher` + `MovingObstacle`, Rigidbody cinemático que empuja al jugador). Todos tienen collider. La barra giratoria y los pilares son **mortales** (`DeadlyObstacle`): tocarlos es Game Over. |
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
Usé un asistente de IA (Claude) para generar la base del proyecto: scripts, escenas, materiales, prefabs y sonidos generados por código (`Editor/GameBuilder.cs`), y para entender los conceptos. *(Completar con lo que hagas tú: pruebas, ajustes, cambios al nivel, etc.)*

## Roles
Trabajo individual: Nicolás Espinoza.
