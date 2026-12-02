# Configuração do Unity Authentication e Leaderboards

O projeto usa Unity 6.3 (6000.3.5f2) e os pacotes Authentication 3.8.1 e Leaderboards 2.3.4.

## Vincular o projeto UGS

1. Abra a cópia do projeto no Unity Hub.
2. No Editor, abra **Edit > Project Settings > Services** e vincule o projeto a um Unity Gaming Services Project. Use o mesmo ambiente em que o placar será criado.
3. Abra **Services > Authentication > Configure**, habilite **Username & Password** e salve.
4. No Unity Dashboard, abra **Development > Products > Leaderboards** e crie um placar com:
   - ID: `astar-tank-battle-score` (precisa corresponder ao campo `Leaderboard Id` do `DataManager` na cena `UmaTank`);
   - ordenação: **Descending**;
   - estratégia: **Best Score / keepBest**;
   - sem reset agendado.

O ID do projeto e a configuração dos serviços pertencem ao Dashboard da equipe; cada integrante precisa usar o mesmo projeto e ambiente UGS para compartilhar contas e resultados.

## Pontuação

Cada eliminação vale 100 pontos. Em caso de vitória, o jogador também recebe 500 pontos fixos e um bônus variável igual ao tempo restante, arredondado para o inteiro mais próximo. O jogo envia a pontuação de cada partida ao Leaderboards. Com a estratégia `Best Score`, o serviço mantém a maior pontuação de cada ID de jogador.

## Login e nome exibido

- **Convidado:** Unity Authentication cria ou recupera a conta anônima e fornece o Player ID. O apelido é obtido por `GetPlayerNameAsync`; a Unity gera um nome se ainda não houver um.
- **Usuário e senha:** o nome de usuário é a credencial de login; o apelido é separado e salvo como nome público do jogador.
- O serviço exige usuário de 3 a 20 caracteres (`A-Z`, `a-z`, números, `.`, `-`, `@`, `_`) e senha de 8 a 30 caracteres com maiúscula, minúscula, número e símbolo.
- Contas convidadas sem credencial vinculada não podem ser recuperadas em outro dispositivo. O leaderboard continua associado ao ID anônimo daquela instalação/perfil.

## Verificação manual no Editor

1. Entre como convidado, jogue uma partida e confira que a tela de resultado confirma o envio.
2. Volte ao menu e abra o ranking; confirme nome, pontuação e posição.
3. Cadastre um usuário, faça login e repita o fluxo.
4. Compare os IDs e as pontuações em **Player Management** e **Leaderboards** no Dashboard.

O placar é enviado do cliente Unity e não usa Cloud Code para validar a legitimidade da pontuação; para esta atividade acadêmica, a prioridade é demonstrar Authentication e Leaderboards.
