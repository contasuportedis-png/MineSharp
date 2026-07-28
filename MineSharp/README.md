# MineSharp

Clone de Minecraft em C# usando OpenTK (OpenGL 3.3).

## Requisitos

- .NET SDK 8.0+
- OpenGL 3.3+ (driver de vídeo)

## Como rodar

```bash
cd MineSharp
dotnet run
```

## Controles

| Tecla | Ação |
|-------|------|
| W/A/S/D | Mover |
| Mouse | Olhar |
| Espaço | Pular |
| Ctrl | Correr |
| Clique Esq | Quebrar bloco |
| Clique Dir | Colocar bloco |
| 1-9 | Selecionar slot do hotbar |

## Estrutura

```
src/
├── Core/          - Loop principal (Game.cs)
├── World/         - Chunks, gerador procedural, mesher
├── Blocks/        - Tipos de bloco, registry
├── Player/        - Jogador, controller, inventário
├── Rendering/     - Renderer, shaders, janela
├── UI/            - HUD
├── IO/            - Input, persistência
├── Utils/         - Noise, raycast, vetores
└── Crafting/      - Sistema de crafting
```

## Status

- [x] Geração procedural (Perlin noise, 5 biomas)
- [x] Sistema de chunks com face culling
- [x] Movimento + colisão AABB
- [x] Quebrar/colocar blocos (raycast DDA)
- [x] Inventário + crafting básico
- [ ] Texture atlas (blocos sem textura atualmente)
- [ ] Salvamento completo de chunks
- [ ] Text rendering para UI
- [ ] Mobs / NPCs
