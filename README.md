# STAR HUNTER

Jogo 2D desenvolvido na Unity para a disciplina **Jogos Digitais 2026.1** do Insper.

Pilote uma nave pelo espaço, colete todas as estrelas douradas e sobreviva aos inimigos que perseguem você. Quanto mais rápido terminar, maior o score final.

## Como jogar

- **Movimento:** `WASD`, setas do teclado ou **joystick/controle Xbox**
- **Objetivo:** coletar todas as 5 estrelas
- **Inimigos:** 3 naves vermelhas perseguem você — cada toque tira 1 vida (você tem 3)
- **Score:**
  - Coletar estrela: `+100 + bônus de velocidade`
  - Perder vida: mesma penalidade subtraída (pode ficar negativo)
  - Score final ao vencer: `Score × (60 / tempo)` — menor tempo, maior resultado

## Jogar no navegador

Versão WebGL disponível em: *[link do itch.io aqui]*

## Estrutura

- `Assets/` — código-fonte, sprites, áudio, cenas
- `Assets/Scenes/MainMenu.unity` — tela inicial
- `Assets/Scenes/SampleScene.unity` — partida

### Scripts

- `GameController.cs` — estado global (score, tempo, vidas, condições de vitória/derrota)
- `PlayerMovement.cs` — movimento, rotação, dano e invencibilidade da nave
- `EnemyAI.cs` — perseguição dos inimigos
- `HUD.cs` — HUD em jogo (score, tempo, vidas)
- `UIManager.cs` — painel de fim de jogo
- `MenuActions.cs` — botões de menu/reinício

## Créditos de assets

- **Sprites:** [Kenney — Space Shooter Remastered](https://kenney.nl/assets/space-shooter-redux) (CC0 / domínio público)
- **Áudio:** trilha e efeitos sonoros de Freesound.org (CC0)
- **Fonte:** Unity built-in Legacy Runtime + TextMeshPro

## Autor

Enzo Patelli Junqueira — Insper, Jogos Digitais 2026.1

Professores: Tiago Sanches, Gustavo Braga / Téc. Pedro Emil
