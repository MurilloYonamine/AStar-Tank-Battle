# UmaTank - documentação do projeto

Esta versão da atividade usa **Unity Authentication** e **Unity Leaderboards**. Reaproveitamos o jogo de tanques desenvolvido em **Inteligência Artificial para Jogos**, com autorização do professor Eduardo, mantendo os modelos e a movimentação com A*. O pathfinding veio de uma atividade de **Agentes Inteligentes** do semestre anterior, cujo reaproveitamento também foi autorizado.

O jogo oferece login como convidado ou com usuário e senha. O Unity Player ID e o apelido identificam o jogador; o leaderboard registra sua maior pontuação.

O objetivo é eliminar dez inimigos em até três minutos. Cada eliminação vale 100 pontos. Nas vitórias, o jogador recebe um bônus fixo de 500 pontos e outro bônus calculado com base no tempo restante. O leaderboard ordena da maior para a menor pontuação e mantém a melhor marca de cada jogador.

## Onde encontrar as explicações

| Assunto | Arquivo |
| --- | --- |
| Regras, controles, autoria e uso de IA | [BattleSessionController.cs](../Assets/Scripts/Game/BattleSessionController.cs) |
| Configuração do Unity Authentication e Leaderboards | [Configuracao_Unity_Authentication_Leaderboards.md](Configuracao_Unity_Authentication_Leaderboards.md) |
| Integração da autenticação e pontuações | [DataManager.cs](../Assets/Scripts/Backend/DataManager.cs) |
| A* reaproveitado e adaptações | [AStarPathfinder.cs](../Assets/Scripts/Pathfinding/AStarPathfinder.cs) |
| Comportamento das inimigas, movimento e combate | Comentários em `Assets/Scripts/Pathfinding` e `Assets/Scripts/Tanks` |
| Habilidades das aparências | [Skins_UniqueSkills.md](Skins_UniqueSkills.md) |
| Como colocar as imagens das habilidades e os áudios | [Guia_JP_Imagens_e_Vozes.pdf](Guia_JP_Imagens_e_Vozes.pdf) |

## Como abrir e configurar

1. Abra o projeto na Unity 6000.3.5f2 e a cena `Assets/Scenes/UmaTank.unity`.
2. Vincule o projeto a um projeto e ambiente UGS da equipe e habilite o provedor Username & Password.
3. No Unity Dashboard, crie o leaderboard `UmaTank_Score`, com ordenação descendente e estratégia Best Score.
4. No componente `DataManager`, confira o ID do leaderboard e use o mesmo ambiente UGS ligado ao Editor.
5. Entre como convidado ou cadastre um usuário, escolha personagem e inicie a partida.

Consulte [as etapas detalhadas de configuração](Configuracao_Unity_Authentication_Leaderboards.md). Contas convidadas não têm recuperação garantida em outro dispositivo. O modo local JSON legado pode ser ativado no componente `DataManager`, mas seus dados ficam no dispositivo e não sincronizam com UGS. A pontuação UGS é enviada pelo cliente sem validação por Cloud Code, pois isso não faz parte do escopo obrigatório da atividade.

Para a entrega, compacte o projeto Unity incluindo `Assets`, `Packages` e `ProjectSettings`. A configuração de projeto/ambiente UGS e a criação do leaderboard precisam ser concluídas no Dashboard da equipe.

## Testes

As alterações de Authentication e Leaderboards ainda precisam ser verificadas no Editor com o projeto UGS vinculado. O checklist de verificação manual está no guia de configuração; não declaramos resultados de testes nesta documentação.

## Créditos

As personagens, os modelos originais, as falas e as imagens são de **Umamusume: Pretty Derby**, da **Cygames**. Todos os direitos desses materiais pertencem à Cygames. Usamos modelos extraídos do jogo e disponibilizados por fãs no Sketchfab.

A música da tela de derrota é **[Sad game over](https://opengameart.org/content/sad-game-over)**, de **Emma_MA**, disponibilizada em **CC0**.

Outras fontes usadas no projeto:

| Asset | Fonte | Onde foi usado |
| --- | --- | --- |
| Low poly tree, de kiprus | [Free3D](https://free3d.com/3d-model/low_poly_tree-816203.html) | Árvores do cenário. |
| Stylized bush | [Sketchfab](https://sketchfab.com/3d-models/stylized-bush-9d9ce79d3ae040619e96d5b22c7de1a6) | Arbustos do cenário. |
| Animações de dano, ataque, dança/vitória e morte | [Adobe Mixamo](https://www.mixamo.com/) | Animações das personagens. |
| Ultimate UI SFX Pack, de JDSherbert | [itch.io](https://jdsherbert.itch.io/ultimate-ui-sfx-pack) | Sons do menu. |
| 2 High Quality Explosions, de Michel Baradari | [OpenGameArt](https://opengameart.org/content/2-high-quality-explosions) | Sons dos tiros. |
| Roboto Regular, de Christian Robertson / The Roboto Project Authors | [Repositório da fonte](https://github.com/googlefonts/roboto-3-classic) | Textos do menu. Licença SIL OFL 1.1 incluída em `Assets/Fonts/Roboto-OFL.txt`. |

Os demais links estão no comentário principal e nos arquivos `Credits.txt` das pastas correspondentes. Ainda faltam os links individuais de alguns modelos adicionados depois e a identificação da música original do trecho chamado de “WAN WAN”.
