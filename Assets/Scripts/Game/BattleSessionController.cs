/*
 * UMATANK - DOCUMENTAÇÃO DA ATIVIDADE
 * Unity 6.3 (6000.3.5f2), Unity Authentication e Unity Leaderboards.
 * Integrantes: Hugo Marcos Santos dos Reis, João Pedro Ribeiro Vivas e
 * Murillo Gomes Yonamine. Cena principal: Assets/Scenes/UmaTank.unity.
 *
 * ORIGEM DO PROJETO
 * O jogo de tanques foi desenvolvido para Inteligência Artificial para Jogos
 * e adaptado, com autorização do professor Eduardo, para Games em Sistemas
 * Distribuídos. O exercício original de A* veio da disciplina Agentes Inteligentes
 * do semestre anterior e também foi reaproveitado com autorização. AStarPathfinder.cs
 * identifica o arquivo original e as partes adaptadas.
 *
 * IDEIA DO JOGO E CONTROLES
 * UmaTank é uma batalha de tanques com personagens de Umamusume: Pretty Derby.
 * O jogador entra, lê as instruções, escolhe uma personagem e inicia a partida.
 * WASD/setas movimentam e giram o tanque; Q/E ajustam o canhão; espaço/clique
 * dispara; Shift ativa uma Unique Skill pronta e Esc abre o menu de pausa.
 * O objetivo é eliminar dez inimigos em até 180 segundos de jogo ativo. Atingir
 * a meta vence; ficar sem vida causa derrota; o tempo acabar antes da meta causa
 * empate. Quatro inimigos ficam ativos e são substituídos durante a partida.
 * Depois do resultado, é possível jogar novamente ou voltar ao menu.
 *
 * PONTUAÇÃO E PLACAR
 * Cada eliminação vale 100 pontos. A vitória acrescenta 500 pontos fixos e também
 * um bônus variável conforme os segundos restantes. Unity Leaderboards ordena
 * da maior para a menor pontuação,
 * mantém o melhor resultado de cada jogador e exibe o Top 10; empates ocupam a
 * mesma posição. O ID configurado no DataManager é UmaTank_Score. Derrotas e
 * empates também enviam a pontuação alcançada.
 * A seleção, a contagem regressiva, as pausas e a tela de resultado não contam
 * como tempo ativo da partida. O PauseManager pausa o combate sem zerar
 * Time.timeScale.
 *
 * ORGANIZAÇÃO DO CÓDIGO
 * BattleSessionController controla partida, cronômetro, objetivos, HUD e resultado.
 * CharacterSelectionController e TankAppearance cuidam da seleção e dos modelos.
 * CharacterClassDefinition guarda atributos e configurações de Unique Skills;
 * TankHealth e TankUltimateState controlam vida e efeitos ativos. Trajes diferentes
 * podem ter habilidades próprias; outros trajes da personagem escolhida são
 * excluídos da seleção de inimigos.
 * TankGrid, GridNode e AStarPathfinder fornecem grade e navegação. EnemyTankStateMachine
 * separa patrulha, perseguição, ataque e reposicionamento. EnemyTankMovement segue
 * os nós A* e recupera a rota quando há bloqueios. EnemyTankPerception e AITank
 * controlam detecção, mira e disparo. TankCollisionGuard evita sobreposição entre
 * tanques. EnemyTankSpawner escolhe pontos livres e alcançáveis fora da câmera.
 * Shell, AIShell e ExplosionDamage cuidam dos projéteis e do dano em área. Um tanque
 * não é ferido pelo próprio disparo, mas pode receber dano de outro tanque.
 * BattleAudioController e PauseAudioSettings usam o sistema de áudio do Murillo.
 * DataManager integra autenticação e placar da Unity; também preserva, desligado
 * por padrão, o modo local legado baseado em JSON. O modo JSON não sincroniza com UGS.
 *
 * DADOS E CONFIGURAÇÃO
 * Unity Authentication fornece o Player ID e o nome público do jogador. O acesso
 * pode ser anônimo (convidado) ou por usuário e senha. O nickname e o Player ID
 * acompanham a pontuação no leaderboard. O modo local opcional usa o arquivo
 * Application.persistentDataPath/tank_gamers_local.json e só fica disponível
 * neste dispositivo; não compartilha contas nem resultados entre plataformas.
 * Para configurar UGS, vincule o projeto ao ambiente da equipe, habilite Username
 * & Password no Authentication e configure UmaTank_Score com ordenação descendente
 * e estratégia Best Score. O passo a passo está em
 * Docs/Configuracao_Unity_Authentication_Leaderboards.md.
 *
 * CONTRIBUIÇÕES E USO DE IA
 * Hugo desenvolveu a lógica básica dos inimigos e a organização dos estados,
 * reaproveitou e adaptou o A*, implementou manualmente o HUD e o ranking originais,
 * conectou as telas às funções do Murillo e adicionou clipes de áudio. Nesta
 * atividade, integrou Unity Authentication e Unity Leaderboards.
 * Melhorias de classes, habilidades únicas, mira e disparo tiveram assistência
 * de IA. Murillo desenvolveu o menu, login, backend, salvamento e sistema de áudio
 * originais sem assistência de IA. João Pedro trabalhou na configuração dos
 * modelos e do ambiente, no mapa, nas animações e na configuração dos áudios das
 * personagens.
 * ChatGPT/Codex também foram usados para planejamento, dúvidas durante o projeto
 * e alguns recursos adicionais: mudanças no Input System, prévias rotativas,
 * contagem regressiva e sincronização de áudio, recuperação de colisões,
 * classes, ajustes posteriores de HUD e documentação.
 * As contribuições manuais originais permanecem creditadas acima. Não foram usadas
 * imagens geradas por IA; os recursos visuais vêm das fontes abaixo.
 *
 * CRÉDITOS E REFERÊNCIAS
 * Personagens, modelos originais, vozes e imagens: Umamusume: Pretty Derby,
 * da Cygames. Todos os direitos desses materiais pertencem à Cygames.
 * Jogo oficial: https://umamusume.jp/
 * Foram usados modelos extraídos do jogo e compartilhados por fãs no Sketchfab.
 * Fontes dos modelos:
 * Super Creek: https://sketchfab.com/3d-models/super-creek-mummy-chibi-35e8ec62805e4639971e16fe0d1c5486
 * Fenomeno: https://sketchfab.com/3d-models/fenomeno-chibi-4d70e9d3e9f84fcea59cea4c36a42fbb
 * Silence Suzuka: https://sketchfab.com/3d-models/silence-suzuka-chibi-7bbcd93026544ab185da740c7bf11444
 * Meisho Doto: https://sketchfab.com/3d-models/doto-chibi-6bcf14470d404d749124a395badcbf62
 * Matikanetannhauser: https://sketchfab.com/3d-models/mambo-8802ef2239ea4ef196f4239bfb6d4280
 * Algumas páginas individuais dos demais modelos ainda precisam ser acrescentadas.
 * Fontes e licenças conhecidas dos áudios estão em Credits.txt dentro de Assets/Audio.
 * Créditos das imagens das habilidades: Assets/Skills/Credits.txt.
 * Árvore, kiprus / Free3D: https://free3d.com/3d-model/low_poly_tree-816203.html
 * Arbusto, Sketchfab: https://sketchfab.com/3d-models/stylized-bush-9d9ce79d3ae040619e96d5b22c7de1a6
 * Animações: Adobe Mixamo, https://www.mixamo.com/
 * Fonte Roboto: Christian Robertson / The Roboto Project Authors, SIL OFL 1.1:
 * https://github.com/googlefonts/roboto-3-classic (licença em Assets/Fonts/Roboto-OFL.txt).
 * Estrelas Kenney UI Pack (CC0): https://kenney.nl/assets/ui-pack
 * Fantasy Skybox FREE / Render Knight: https://assetstore.unity.com/packages/package/18353
 * Free Stylized Smoke Effects Pack / Maiami Studio:
 * https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406
 * Efeitos de combate: Gabriel Aguiar Productions Free Quick Effects Vol. 1.
 * Vento da Suzuka: Vefects/Wind VFX URP; a documentação local do pacote foi mantida.
 * Sons de tiro: Michel Baradari / apollo-music.de, CC BY 3.0 (info.txt original):
 * https://opengameart.org/content/2-high-quality-explosions
 * Sons do menu: Ultimate UI SFX Pack, de JDSherbert: https://jdsherbert.itch.io/ultimate-ui-sfx-pack
 * Som de morte: hosch, CC BY-SA 4.0, https://hosch.itch.io
 * Música de vitória: "Victory!", Jon K. Fite, CC BY 3.0: https://opengameart.org/content/victory-2
 * Música de derrota: "Sad game over", Emma_MA, CC0 1.0: https://opengameart.org/content/sad-game-over
 * Movimento do tanque: https://pixabay.com/sound-effects/technology-driving-tank-engine-88503/
 * Contagem regressiva: https://www.youtube.com/watch?v=q_jtMhL-rm8
 * Trecho da música do menu: https://www.youtube.com/shorts/p6sZEQbwN4E
 * Faixa completa: https://www.youtube.com/watch?v=au2BMwKcJTw
 * Trecho da música de jogo: https://www.youtube.com/shorts/dlwTd7LPBT8
 * Fontes das vozes:
 * Suzuka: https://sounds.spriters-resource.com/pc_computer/granbluefantasyversusrising/asset/445151/
 * Fenomeno: https://www.myinstants.com/en/instant/wowok-fenomeno-84122/
 * Creek: https://www.myinstants.com/en/instant/isshou-ni-ganbarimashou-ne-super-creek-8137/
 * Doto: https://www.zedge.net/notification-sounds/b8a7a6ea-9b80-453d-b4dd-6aa53c294719
 * Matikanetannhauser: https://www.myinstants.com/en/instant/matikanetannhauser-uma-musume-pretty-derby-13882/
 * Licenças ainda não confirmadas continuam identificadas dessa forma nos créditos de áudio.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>
/// Controla a partida por tempo, os objetivos, o HUD e a tela de resultado.
/// Envia o resultado ao DataManager ao encerrar a rodada. Seleção, contagem e
/// pausas não entram no tempo ativo; o leaderboard da atividade usa a pontuação.
/// </summary>
public sealed class BattleSessionController : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private UIDocument menuDocument;
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private UIDocument hudDocument;
    [SerializeField] private StyleSheet hudStyle;
    [SerializeField] private TankHealth playerHealth;
    [SerializeField] private TankHealth[] enemyHealths;

    [Header("Match objectives")]
    [SerializeField, Min(1f)] private float matchTimeLimitSeconds = 180f;
    [SerializeField, Min(1)] private int eliminationTarget = 10;

    [Header("Optional character selection and camera")]
    [SerializeField] private CharacterSelectionController characterSelection;
    [SerializeField] private TankAppearance playerAppearance;
    [SerializeField] private TankAppearance[] enemyAppearances;
    [SerializeField] private BattleCameraController battleCamera;
    [SerializeField] private EnemyTankSpawner enemySpawner;

    [Header("Match intro (unscaled seconds)")]
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.3f;
    [SerializeField, Min(0f)] private float cameraSettleTime = 0.75f;
    [SerializeField, Min(0.1f)] private float countdownStepDuration = 1f;
    [SerializeField, Min(0.1f)] private float goDuration = 0.5f;

    [Header("Suzuka ultimate feedback (cosmetic only)")]
    [SerializeField] private GameObject ultimateWindPrefab;
    [SerializeField, Min(.01f)] private float ultimateWindScale = .25f;

    private struct TankSpawn
    {
        public TankHealth Health;
        public Vector3 Position;
        public Quaternion Rotation;
    }

    private TankSpawn[] tankSpawns;
    private PlayerData observedPlayerData;
    private VisualElement hudRoot;
    private VisualElement battleOverlay;
    private VisualElement battleHud;
    private VisualElement defeatScreen;
    private VisualElement healthFill;
    private VisualElement mainMenu;
    private Label healthLabel;
    private Label timeLabel;
    private Label eliminationLabel;
    private Label resultTitleLabel;
    private Label resultEliminationsLabel;
    private Label resultTimeCaptionLabel;
    private Label finalTimeLabel;
    private Label resultRankingNoteLabel;
    private Label saveStatusLabel;
    private Button returnButton;
    private Button retrySaveButton;
    private Button replayButton;
    private Button loginButton;
    private ResultRankingPanel resultRanking;
    private VisualElement pauseScreen;
    private Button resumeButton;
    private readonly Dictionary<Animator, float> pausedAnimatorSpeeds = new();
    private struct PausedBody
    {
        public RigidbodyConstraints Constraints;
        public bool UseGravity;
        public Vector3 Velocity;
        public Vector3 AngularVelocity;
    }
    private readonly Dictionary<Rigidbody, PausedBody> pausedBodies = new();
    private readonly List<Behaviour> pausedProjectiles = new();
    private readonly List<ParticleSystem> pausedParticles = new();
    private bool roundActive;
    private VisualElement matchIntro;
    private VisualElement matchFade;
    private Label countdownLabel;
    private Coroutine roundIntro;
    private Coroutine roundResult;
    private VisualElement resultCharacterPreview;
    private int selectedCharacterIndex;
    private float hudSortingOrder;
    private DateTime roundStartedUtc;
    private DateTime roundFinishedUtc;
    private double roundStartedRealtime;
    private double pausedSeconds;
    private double pausedAtRealtime;
    private double roundDurationSeconds;
    private string roundId;
    private int enemiesKilled;
    private bool saveInProgress;
    private bool matchSaved;
    private string roundOutcome;
    private double activeTimeLimit;
    private int activeEliminationTarget;
    private readonly TankUltimateState playerUltimate = new();
    private VisualElement ultimateCard, ultimateIcon, ultimateMask;
    private Label ultimatePlaceholder, ultimateNameLabel, ultimateStatusLabel;
    private VisualElement ultimateScreenEffect;
    private GameObject ultimateWindInstance;
    private ParticleSystem[] ultimateWindParticles;
    private float ultimateVisualTime;
    private PauseAudioSettings pauseAudioSettings;

    public bool IsRoundActive => roundActive;
    public bool IsBattlePaused { get; private set; }
    public bool IsStartingRound { get; private set; }
    public double RemainingSeconds => Math.Max(0, activeTimeLimit - ElapsedSeconds);

    // A monotonic clock avoids wall-clock corrections; the terminal snapshot never keeps ticking.
    private double ElapsedSeconds => !roundActive ? roundDurationSeconds : Math.Max(0,
        (IsBattlePaused ? pausedAtRealtime : Time.realtimeSinceStartupAsDouble) -
        roundStartedRealtime - pausedSeconds);

    private void Awake()
    {
        if (playerHealth == null || enemyHealths == null)
        {
            Debug.LogError("BattleSessionController needs the player and enemy health references.", this);
            enabled = false;
            return;
        }

        tankSpawns = new TankSpawn[enemyHealths.Length + 1];
        tankSpawns[0] = CaptureSpawn(playerHealth);
        playerHealth.Died += OnPlayerDied;

        for (int i = 0; i < enemyHealths.Length; i++)
        {
            if (enemyHealths[i] == null)
            {
                Debug.LogError("BattleSessionController has a missing enemy health reference.", this);
                enabled = false;
                return;
            }

            tankSpawns[i + 1] = CaptureSpawn(enemyHealths[i]);
            enemyHealths[i].Died += OnEnemyDied;
        }
    }

    private void Start()
    {
        if (menuDocument == null || hudDocument == null || hudStyle == null)
        {
            Debug.LogError("BattleSessionController needs the menu and HUD documents.", this);
            enabled = false;
            return;
        }

        VisualElement menuRoot = menuDocument.rootVisualElement;
        mainMenu = menuRoot.Q<VisualElement>("MainMenu");
        hudRoot = hudDocument.rootVisualElement;
        hudRoot.RegisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
        if (!hudRoot.styleSheets.Contains(hudStyle)) hudRoot.styleSheets.Add(hudStyle);
        hudRoot.pickingMode = PickingMode.Ignore;

        battleOverlay = hudRoot.Q<VisualElement>("BattleOverlay");
        battleHud = hudRoot.Q<VisualElement>("BattleHud");
        defeatScreen = hudRoot.Q<VisualElement>("DefeatScreen");
        resultCharacterPreview = hudRoot.Q<VisualElement>("ResultCharacterPreview");
        healthFill = hudRoot.Q<VisualElement>("HealthFill");
        healthLabel = hudRoot.Q<Label>("HealthLabel");
        timeLabel = hudRoot.Q<Label>("TimeLabel");
        eliminationLabel = hudRoot.Q<Label>("EliminationLabel");
        resultTitleLabel = hudRoot.Q<Label>("ResultTitleLabel");
        resultEliminationsLabel = hudRoot.Q<Label>("ResultEliminationsLabel");
        resultTimeCaptionLabel = hudRoot.Q<Label>("ResultTimeCaptionLabel");
        finalTimeLabel = hudRoot.Q<Label>("FinalTimeLabel");
        resultRankingNoteLabel = hudRoot.Q<Label>("ResultRankingNoteLabel");
        saveStatusLabel = hudRoot.Q<Label>("SaveStatusLabel");
        returnButton = hudRoot.Q<Button>("ReturnToMenuButton");
        retrySaveButton = hudRoot.Q<Button>("RetrySaveButton");
        replayButton = hudRoot.Q<Button>("ReplayButton");
        loginButton = hudRoot.Q<Button>("ReturnToLoginButton");
        resultRanking = new ResultRankingPanel(hudRoot);
        pauseScreen = hudRoot.Q<VisualElement>("PauseScreen");
        resumeButton = hudRoot.Q<Button>("ResumeButton");
        matchIntro = hudRoot.Q<VisualElement>("MatchIntro");
        matchFade = hudRoot.Q<VisualElement>("MatchFade");
        countdownLabel = hudRoot.Q<Label>("CountdownLabel");
        ultimateCard = hudRoot.Q<VisualElement>("UltimateCard");
        ultimateIcon = hudRoot.Q<VisualElement>("UltimateIcon");
        ultimateMask = hudRoot.Q<VisualElement>("UltimateMask");
        ultimatePlaceholder = hudRoot.Q<Label>("UltimatePlaceholder");
        ultimateNameLabel = hudRoot.Q<Label>("UltimateNameLabel");
        ultimateStatusLabel = hudRoot.Q<Label>("UltimateStatusLabel");
        ultimateScreenEffect = hudRoot.Q<VisualElement>("UltimateScreenEffect");
        pauseAudioSettings = new PauseAudioSettings(menuRoot, hudRoot);
        hudSortingOrder = hudDocument.sortingOrder;
        returnButton.clicked += ReturnToMenu;
        retrySaveButton.clicked += RetrySaveMatch;
        if (replayButton != null) replayButton.clicked += ReplayRound;
        if (loginButton != null) loginButton.clicked += ReturnToLogin;
        retrySaveButton.style.display = DisplayStyle.None;
        if (resumeButton != null) resumeButton.clicked += ResumeFromButton;
        if (pauseScreen != null) pauseScreen.style.display = DisplayStyle.None;
        battleOverlay.style.display = DisplayStyle.None;
        defeatScreen.style.display = DisplayStyle.None;
        HideMatchIntro();

        if (characterSelection != null)
        {
            characterSelection.Selected += BeginSelectedRound;
            characterSelection.Cancelled += CancelCharacterSelection;
        }

        // Keep Murilo's StartGame/score API, but let this scene own Escape navigation.
        // GameManager's legacy Update would end/save the round and quit instead of resuming.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.enabled = false;
        }
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || hudRoot == null)
        {
            return;
        }

        PlayerData currentData = manager.PlayerData;
        bool startRequested = !roundActive && !IsStartingRound &&
            (characterSelection == null || !characterSelection.IsOpen) &&
            PauseManager.Instance != null && !PauseManager.Instance.IsPaused;
        if (currentData != null &&
            (!ReferenceEquals(currentData, observedPlayerData) || startRequested))
        {
            ClearBattlePause();
            StopRoundIntro();
            StopRoundResult();
            ReleaseBattleCharacters();
            roundActive = false;
            enemySpawner?.StopSpawning(true);
            // AuthMenu may reuse a cached account. Keep it untouched and give this round
            // its own score, retaining the ID and fields used by Murilo's existing API.
            observedPlayerData = new PlayerData(currentData.id, currentData.name,
                currentData.email, currentData.password, 0,
                currentData.created_at, currentData.updated_at)
            { playerId = currentData.playerId };
            manager.StartGame(observedPlayerData);
            battleOverlay.style.display = DisplayStyle.None;
            defeatScreen.style.display = DisplayStyle.None;
            menuDocument.rootVisualElement.style.display = DisplayStyle.None;
            BattleAudioController.StopMusic();
            if (characterSelection != null)
            {
                roundActive = false;
                GameManager.Instance.enabled = false;
                PauseManager.Instance.SetPause(true);
                characterSelection.Open();
            }
            else
            {
                BeginRound();
            }
        }

        if (roundActive)
        {
            // Resolve the deadline before accepting another pause or scoring a late kill.
            if (!IsBattlePaused && ElapsedSeconds >= activeTimeLimit)
            {
                FinishRound(playerHealth.IsDead ? "derrota" : "empate");
                return;
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetBattlePaused(!IsBattlePaused);
            UpdatePlayerUltimate();
            RefreshUltimateFeedback();
            RefreshHud();
        }
    }

    /// <summary>
    /// Pauses only a live battle. Suspends gameplay/physics without changing Time.timeScale,
    /// saving scores or changing the existing menu/selection pause state.
    /// </summary>
    public void SetBattlePaused(bool paused)
    {
        if (!roundActive || IsStartingRound || playerHealth.IsDead ||
            pauseScreen == null || paused == IsBattlePaused) return;

        if (paused)
        {
            IsBattlePaused = true;
            StartPauseTimer();
            PauseManager.Instance?.SetPause(true);
            // Keep the global Unity clock running. Retain each dynamic body's original
            // constraints, gravity and momentum so projectile trajectories can resume.
            foreach (Rigidbody body in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
            {
                if (body.isKinematic) continue;
                pausedBodies.Add(body, new PausedBody
                {
                    Constraints = body.constraints,
                    UseGravity = body.useGravity,
                    Velocity = body.linearVelocity,
                    AngularVelocity = body.angularVelocity
                });
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.useGravity = false;
                body.constraints = RigidbodyConstraints.FreezeAll;
            }
            // Prevent projectile FixedUpdate from replacing the saved momentum while paused.
            foreach (Shell shell in FindObjectsByType<Shell>(FindObjectsSortMode.None))
                SuspendProjectile(shell);
            foreach (AIShell shell in FindObjectsByType<AIShell>(FindObjectsSortMode.None))
                SuspendProjectile(shell);
            foreach (ParticleSystem particles in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                if (!particles.isPlaying) continue;
                pausedParticles.Add(particles);
                particles.Pause(false);
            }
            // Battle models use unscaled animation for death/results; freeze them explicitly here.
            foreach (TankSpawn spawn in tankSpawns)
            {
                if (spawn.Health == null) continue;
                foreach (Animator animator in spawn.Health.GetComponentsInChildren<Animator>(true))
                {
                    if (pausedAnimatorSpeeds.ContainsKey(animator)) continue;
                    pausedAnimatorSpeeds.Add(animator, animator.speed);
                    animator.speed = 0f;
                }
            }
            pauseScreen.style.display = DisplayStyle.Flex;
            pauseAudioSettings?.Refresh();
            hudRoot.pickingMode = PickingMode.Position;
            resumeButton?.Focus();
        }
        else
        {
            ClearBattlePause();
        }
    }

    private void ResumeFromButton()
    {
        if (!IsBattlePaused) return;
        BattleAudioController.PlayButtonClick();
        SetBattlePaused(false);
    }

    private void OnHudGeometryChanged(GeometryChangedEvent change)
    {
        // Long save errors must not squeeze the character preview out of a small Game view.
        hudRoot.EnableInClassList("battle-compact", change.newRect.height < 720f);
    }

    private void SuspendProjectile(Behaviour projectile)
    {
        if (!projectile.enabled) return;
        pausedProjectiles.Add(projectile);
        projectile.enabled = false;
    }

    /// <summary>Restores only state owned by this overlay, including scene unload and round end.</summary>
    private void ClearBattlePause()
    {
        if (IsBattlePaused)
        {
            FinishPauseTimer();
            foreach (KeyValuePair<Animator, float> entry in pausedAnimatorSpeeds)
                if (entry.Key != null) entry.Key.speed = entry.Value;
            pausedAnimatorSpeeds.Clear();
            foreach (KeyValuePair<Rigidbody, PausedBody> entry in pausedBodies)
            {
                if (entry.Key == null) continue;
                Rigidbody body = entry.Key;
                body.constraints = entry.Value.Constraints;
                body.useGravity = entry.Value.UseGravity;
                if (!body.isKinematic)
                {
                    body.linearVelocity = entry.Value.Velocity;
                    body.angularVelocity = entry.Value.AngularVelocity;
                }
            }
            pausedBodies.Clear();
            foreach (Behaviour projectile in pausedProjectiles)
                if (projectile != null) projectile.enabled = true;
            pausedProjectiles.Clear();
            foreach (ParticleSystem particles in pausedParticles)
                if (particles != null) particles.Play(false);
            pausedParticles.Clear();
            IsBattlePaused = false;
            PauseManager.Instance?.SetPause(false);
        }
        if (pauseScreen != null) pauseScreen.style.display = DisplayStyle.None;
        if (hudRoot != null) hudRoot.pickingMode = PickingMode.Ignore;
    }

    // The Unity clock keeps running; only this match's active duration excludes its battle pauses.
    private void StartPauseTimer()
    {
        if (roundActive) pausedAtRealtime = Time.realtimeSinceStartupAsDouble;
    }

    private void FinishPauseTimer()
    {
        if (pausedAtRealtime <= 0) return;
        pausedSeconds += Time.realtimeSinceStartupAsDouble - pausedAtRealtime;
        pausedAtRealtime = 0;
    }

    private void OnDestroy()
    {
        ReleaseBattleCharacters();
        resultRanking?.Dispose();
        pauseAudioSettings?.Dispose();
        if (ultimateWindInstance != null) Destroy(ultimateWindInstance);
        hudRoot?.UnregisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
        ClearBattlePause();
        if (characterSelection != null)
        {
            characterSelection.Selected -= BeginSelectedRound;
            characterSelection.Cancelled -= CancelCharacterSelection;
        }
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }

        if (enemyHealths != null)
        {
            foreach (TankHealth enemyHealth in enemyHealths)
            {
                if (enemyHealth != null)
                {
                    enemyHealth.Died -= OnEnemyDied;
                }
            }
        }

        if (returnButton != null)
        {
            returnButton.clicked -= ReturnToMenu;
        }
        if (retrySaveButton != null) retrySaveButton.clicked -= RetrySaveMatch;
        if (replayButton != null) replayButton.clicked -= ReplayRound;
        if (loginButton != null) loginButton.clicked -= ReturnToLogin;
        if (resumeButton != null) resumeButton.clicked -= ResumeFromButton;
    }

    private void OnDisable()
    {
        StopPlayerUltimate();
        ClearBattlePause();
        enemySpawner?.StopSpawning();
        StopRoundIntro();
        StopRoundResult();
        ReleaseBattleCharacters();
    }

    private static TankSpawn CaptureSpawn(TankHealth health)
    {
        return new TankSpawn
        {
            Health = health,
            Position = health.transform.position,
            Rotation = health.transform.rotation
        };
    }

    private void BeginSelectedRound(int selectedIndex)
    {
        if (IsStartingRound) return;
        selectedCharacterIndex = selectedIndex;
        if (matchIntro != null && matchFade != null && countdownLabel != null)
        {
            IsStartingRound = true;
            roundIntro = StartCoroutine(PlayRoundIntro(selectedIndex));
            return;
        }

        characterSelection.Close();
        IsStartingRound = true;                                          // bloqueia clique duplo
        roundIntro = StartCoroutine(ApplyThenBeginRound(selectedIndex)); // carrega e só então começa
        BeginRound();
    }

    private IEnumerator ApplySelectedCharactersAsync(int selectedIndex) {
        CharacterSelectionController.CharacterOption selected = characterSelection.GetCharacter(selectedIndex); // jogador
        List<int> candidates = characterSelection.CreateEnemyRoster(selectedIndex, enemyAppearances.Length);    // elenco inimigo
        int pending = 0;                                    // quantos modelos ainda estão carregando
        bool failed = false;                                // algum falhou?
        void Done(bool ok) { pending--; if (!ok) failed = true; } // callback comum aos 5 carregamentos

        pending++;                                          // conta o jogador
        playerAppearance.ApplyCharacterAsync(selected.ModelRef, selected.DisplayName, selected.ClassDefinition, Done); // dispara o jogador

        if (candidates.Count < enemyAppearances.Length)     // mesma validação de antes
            Debug.LogError("Character selection needs four distinct enemy character families.", this);
        else
            for (int i = 0; i < enemyAppearances.Length; i++) {
                if (enemyAppearances[i] == null) continue;  // slot vazio
                CharacterSelectionController.CharacterOption option = characterSelection.GetCharacter(candidates[i]);
                pending++;                                  // conta o inimigo
                enemyAppearances[i].ApplyCharacterAsync(option.ModelRef, option.DisplayName, option.ClassDefinition, Done); // dispara o inimigo
            }

        float deadline = Time.unscaledTime + 20f;           // limite de segurança para nunca travar a partida
        while (pending > 0 && Time.unscaledTime < deadline) yield return null; // espera os 5 (funciona com timeScale 0)
        if (failed || pending > 0) Debug.LogError("[Addressables] Nem todos os personagens carregaram.", this); // relata falhas
    }
    private IEnumerator ApplyThenBeginRound(int selectedIndex) {
        yield return ApplySelectedCharactersAsync(selectedIndex); // espera os 5 modelos
        roundIntro = null;                                        // coroutine concluída
        IsStartingRound = false;                                  // libera o início
        BeginRound();                                             // começa a rodada
    }

    private IEnumerator PlayRoundIntro(int selectedIndex)
    {
        // Cover the selection first; move/reset actors and switch cameras only behind the fade.
        roundActive = false;
        GameManager.Instance.enabled = false;
        PauseManager.Instance.SetPause(true);
        hudDocument.sortingOrder = Mathf.Max(30f, hudSortingOrder);
        hudRoot.pickingMode = PickingMode.Position;
        matchIntro.style.display = DisplayStyle.Flex;
        countdownLabel.style.display = DisplayStyle.None;
        yield return FadeMatch(0f, 1f);

        characterSelection.Close();
        yield return ApplySelectedCharactersAsync(selectedIndex); // [ALTERADO] carrega os 5 modelos atrás do fade e só continua quando terminarem
        PrepareRound();
        // Cinemachine can finish the overview -> player blend while the screen is black.
        yield return new WaitForSecondsRealtime(cameraSettleTime);
        yield return FadeMatch(1f, 0f);

        countdownLabel.style.display = DisplayStyle.Flex;
        for (int number = 1; number <= 3; number++)
        {
            countdownLabel.text = number.ToString();
            BattleAudioController.PlayCountdown(number);
            yield return new WaitForSecondsRealtime(countdownStepDuration);
        }
        countdownLabel.text = "JÁ!";
        BattleAudioController.PlayMatchStart();
        yield return new WaitForSecondsRealtime(goDuration);

        HideMatchIntro();
        IsStartingRound = false;
        roundIntro = null;
        StartCombat();
    }

    private IEnumerator FadeMatch(float from, float to)
    {
        float elapsed = 0f;
        matchFade.style.opacity = from;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            matchFade.style.opacity = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }
        matchFade.style.opacity = to;
    }

    private void HideMatchIntro()
    {
        if (matchIntro != null) matchIntro.style.display = DisplayStyle.None;
        if (hudDocument != null) hudDocument.sortingOrder = hudSortingOrder;
        if (hudRoot != null) hudRoot.pickingMode = PickingMode.Ignore;
    }

    private void StopRoundIntro()
    {
        if (roundIntro != null) StopCoroutine(roundIntro);
        roundIntro = null;
        IsStartingRound = false;
        HideMatchIntro();
    }

    private void CancelCharacterSelection()
    {
        enemySpawner?.StopSpawning(true);
        // Cancelling an unstarted round must not submit a score to the server.
        GameManager.Instance.enabled = false;
        PauseManager.Instance.SetPause(true);
        ShowMainMenu();
        if (battleCamera != null) battleCamera.ShowMenu();
    }

    private void BeginRound()
    {
        PrepareRound();
        StartCombat();
    }

    /// <summary>
    /// Restores pooled actors, class attributes and authored spawn poses while combat is suspended.
    /// This is preparation, not a persisted attempt: no UUID or match start time is assigned here.
    /// </summary>
    private void PrepareRound()
    {
        StopPlayerUltimate();
        playerUltimate.Configure(playerAppearance != null ? playerAppearance.ClassDefinition : null);
        ClearBattlePause();
        ClearCombatObjects();
        activeTimeLimit = Math.Max(1, matchTimeLimitSeconds);
        activeEliminationTarget = Math.Max(1, eliminationTarget);
        enemiesKilled = 0;
        roundDurationSeconds = 0;
        roundOutcome = null;

        foreach (TankSpawn spawn in tankSpawns)
        {
            GameObject tank = spawn.Health.gameObject;
            tank.SetActive(false);
            ApplySupportedClassAttributes(tank);
            spawn.Health.RestoreFullHealth();
            tank.transform.SetPositionAndRotation(spawn.Position, spawn.Rotation);

            if (tank.TryGetComponent(out Rigidbody body))
            {
                body.position = spawn.Position;
                body.rotation = spawn.Rotation;
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }

            tank.SetActive(enemySpawner == null || spawn.Health == playerHealth);
        }

        Physics.SyncTransforms();

        if (playerHealth.TryGetComponent(out Drive drive) && drive.cannon != null)
        {
            drive.ResetAim();
            drive.ResetWeaponCooldown();
        }

        foreach (TankHealth enemyHealth in enemyHealths)
        {
            if (enemyHealth.TryGetComponent(out AITank aiTank))
            {
                aiTank.ResetForNewRound();
            }

            if (enemyHealth.TryGetComponent(out EnemyTankStateMachine stateMachine))
            {
                stateMachine.ResetForNewRound();
            }
        }

        enemySpawner?.PrepareForRound();
        if (battleCamera != null) battleCamera.ShowBattle(playerHealth.transform);
        battleOverlay.style.display = DisplayStyle.Flex;
        hudRoot.pickingMode = IsStartingRound ? PickingMode.Position : PickingMode.Ignore;
        battleHud.style.display = DisplayStyle.Flex;
        defeatScreen.style.display = DisplayStyle.None;
        RefreshHud();
    }

    /// <summary>
    /// Commits the intro-to-combat boundary: a fresh attempt starts its clock, skill and spawner.
    /// Returning to selection or cancelling the intro must never call this method implicitly.
    /// </summary>
    private void StartCombat()
    {
        playerUltimate.Configure(playerAppearance != null ? playerAppearance.ClassDefinition : null);
        playerHealth.SetUniqueSkillState(playerUltimate);
        BattleAudioController.PlayGameplayMusic();
        // A UUID identifies one attempt, not the account; selection/countdown are not timed.
        GameManager.Instance.enabled = false;
        roundId = Guid.NewGuid().ToString("D");
        roundStartedUtc = DateTime.UtcNow;
        roundStartedRealtime = Time.realtimeSinceStartupAsDouble;
        pausedSeconds = 0;
        pausedAtRealtime = 0;
        enemiesKilled = 0;
        roundDurationSeconds = 0;
        roundOutcome = null;
        saveInProgress = false;
        matchSaved = false;
        saveStatusLabel.text = "";
        retrySaveButton.style.display = DisplayStyle.None;
        if (PauseManager.Instance != null) PauseManager.Instance.SetPause(false);
        roundActive = true;
        enemySpawner?.StartSpawning();
        RefreshHud();
    }

    private void OnEnemyDied(TankHealth enemyHealth, GameObject source)
    {
        if (!roundActive || IsBattlePaused || source != playerHealth.gameObject ||
            GameManager.Instance == null || GameManager.Instance.PlayerData == null)
        {
            return;
        }

        if (playerHealth.IsDead || ElapsedSeconds >= activeTimeLimit)
        {
            FinishRound(playerHealth.IsDead ? "derrota" : "empate");
            return;
        }

        playerUltimate.AddElimination();
        enemiesKilled++;
        RefreshHud();
        if (enemiesKilled >= activeEliminationTarget)
        {
            FinishRound("vitoria");
            return;
        }
        if (!playerHealth.IsDead && characterSelection != null &&
            selectedCharacterIndex >= 0 && selectedCharacterIndex < characterSelection.CharacterCount)
            BattleAudioController.TryPlayEliminationVoice(characterSelection.GetCharacter(selectedCharacterIndex).VoiceRef);
    }

    private void OnPlayerDied(TankHealth health, GameObject source)
    {
        FinishRound("derrota");
    }

    /// <summary>
    /// The first terminal condition wins. Snapshot all submitted data once so retries
    /// cannot change the duration, outcome or UUID of an already finished match.
    /// </summary>
    private void FinishRound(string outcome)
    {
        if (!roundActive) return;
        roundDurationSeconds = Math.Round(Math.Max(0.001, Math.Min(activeTimeLimit, ElapsedSeconds)),
            3, MidpointRounding.AwayFromZero);
        roundActive = false;
        // UTC records the wall-clock endpoint; performance is the separate pause-adjusted duration.
        roundFinishedUtc = DateTime.UtcNow;
        roundOutcome = outcome;
        StopPlayerUltimate();
        ClearBattlePause();
        enemySpawner?.StopSpawning();
        StopCombatDamage();
        BattleAudioController.StopMusic();
        BattleAudioController.StopCharacterVoice();

        if (PauseManager.Instance != null)
        {
            PauseManager.Instance.SetPause(true);
        }

        GameManager manager = GameManager.Instance;
        manager.enabled = false;

        resultTimeCaptionLabel.text = outcome == "vitoria" ? "TEMPO DE CONCLUSÃO" : "DURAÇÃO DA PARTIDA";
        finalTimeLabel.text = MatchTime.Format(roundDurationSeconds);
        resultTitleLabel.text = outcome == "vitoria" ? "VITÓRIA!" :
            outcome == "empate" ? "EMPATE — TEMPO ESGOTADO" : "DERROTA";
        resultEliminationsLabel.text = $"PONTUAÇÃO: {CalculateMatchScore()} ({enemiesKilled} eliminações)";
        resultRankingNoteLabel.text = outcome == "vitoria"
            ? "Aguardando envio para consultar sua colocação."
            : "Sua pontuação desta partida também será enviada ao leaderboard.";
        resultRanking?.Prepare(true);
        // Only the new match endpoint is called, not the legacy account-score update.
        RetrySaveMatch();
        RefreshHud();
        if (playerHealth.IsDead && playerHealth.DeathAnimationDuration > 0f)
            roundResult = StartCoroutine(WaitForDeathThenShowResult(playerHealth.DeathAnimationDuration));
        else ShowRoundResult();
    }

    private IEnumerator WaitForDeathThenShowResult(float duration)
    {
        yield return new WaitForSecondsRealtime(duration + 0.15f);
        roundResult = null;
        ShowRoundResult();
    }

    private void ShowRoundResult()
    {
        BattleAudioController.PlayResult(roundOutcome);
        hudRoot.pickingMode = PickingMode.Position;
        battleHud.style.display = DisplayStyle.None;
        defeatScreen.style.display = DisplayStyle.Flex;
        characterSelection?.ShowResultPreview(selectedCharacterIndex, resultCharacterPreview, roundOutcome);
    }

    /// <summary>
    /// Submits the frozen result once at a time. A retry uses the same UUID/payload, and only
    /// server acknowledgment unlocks the saved state and a query for the resulting ranking.
    /// </summary>
    private void RetrySaveMatch()
    {
        if (saveInProgress || matchSaved) return;
        saveInProgress = true;
        saveStatusLabel.text = "Enviando pontuação...";
        retrySaveButton.style.display = DisplayStyle.None;
        returnButton.SetEnabled(false);
        replayButton?.SetEnabled(false);
        loginButton?.SetEnabled(false);

        // keepBest makes a retry with the same score safe: it cannot increase the stored score twice.
        string submittedId = roundId;
        int matchScore = CalculateMatchScore();
        GameManager.Instance.DataManager.SaveMatch(observedPlayerData.id, submittedId,
            roundStartedUtc, roundFinishedUtc, roundDurationSeconds, roundOutcome, matchScore, enemiesKilled,
            (success, error) =>
            {
                if (this == null || submittedId != roundId) return;
                saveInProgress = false;
                returnButton.SetEnabled(true);
                replayButton?.SetEnabled(true);
                loginButton?.SetEnabled(true);
                if (success)
                {
                    matchSaved = true;
                    saveStatusLabel.text = "Pontuação enviada com sucesso.";
                    // Query only after the score submission is confirmed.
                    resultRanking?.Load(GameManager.Instance.DataManager, observedPlayerData.id, roundId, roundDurationSeconds);
                }
                else
                {
                    saveStatusLabel.text = error + " Você pode tentar novamente ou voltar.";
                    retrySaveButton.style.display = DisplayStyle.Flex;
                }
            });
    }

    private int CalculateMatchScore()
    {
        int speedBonus = roundOutcome == "vitoria"
            ? Mathf.RoundToInt(Mathf.Max(0f, 180f - (float)roundDurationSeconds))
            : 0;
        int victoryBonus = roundOutcome == "vitoria"
            ? 500
            : 0;
        return enemiesKilled * 100 + victoryBonus + speedBonus;
    }

    private void StopRoundResult()
    {
        resultRanking?.Close();
        if (roundResult != null) StopCoroutine(roundResult);
        roundResult = null;
        characterSelection?.Close();
    }

    private void ReturnToMenu()
    {
        StopPlayerUltimate();
        BattleAudioController.PlayButtonClick();
        roundActive = false;
        ClearBattlePause();
        enemySpawner?.StopSpawning(true);
        StopRoundIntro();
        StopRoundResult();
        ReleaseBattleCharacters();
        if (GameManager.Instance != null) GameManager.Instance.enabled = false;
        if (PauseManager.Instance != null) PauseManager.Instance.SetPause(true);
        if (battleCamera != null) battleCamera.ShowMenu();
        defeatScreen.style.display = DisplayStyle.None;
        battleOverlay.style.display = DisplayStyle.None;
        hudRoot.pickingMode = PickingMode.Ignore;
        ShowMainMenu();
    }

    private void ReplayRound()
    {
        if (roundActive || IsStartingRound || saveInProgress || observedPlayerData == null) return;
        BattleAudioController.PlayButtonClick();
        StopRoundResult();
        ReleaseBattleCharacters();
        defeatScreen.style.display = DisplayStyle.None;
        battleOverlay.style.display = DisplayStyle.None;
        PlayerData player = observedPlayerData;
        // Reuse the authenticated account, not its finished round. Update opens selection again;
        // StartCombat supplies a fresh UUID and resets time, eliminations, HP and skill charge.
        GameManager.Instance.StartGame(new PlayerData(player.id, player.name, player.email, null, 0,
            player.created_at, player.updated_at) { playerId = player.playerId });
    }

    private void ReturnToLogin()
    {
        ReturnToMenu();
        GameManager.Instance?.DataManager?.CancelLogin();
        MenuManager menu = menuManager != null ? menuManager : MenuManager.Instance;
        menu?.OpenPlayScreen();
    }

    private void ShowMainMenu()
    {
        BattleAudioController.PlayMenuMusic();
        menuDocument.rootVisualElement.style.display = DisplayStyle.Flex;
        // Use the public navigation API so login, score and settings are closed too.
        MenuManager menu = menuManager != null ? menuManager : MenuManager.Instance;
        if (menu != null) menu.OpenMainMenu();
        else if (mainMenu != null) mainMenu.style.display = DisplayStyle.Flex;
    }

    private void RefreshHud()
    {
        healthLabel.text = $"{playerHealth.CurrentHealth} / {playerHealth.MaxHealth}";
        float healthPercent = playerHealth.MaxHealth > 0
            ? 100f * playerHealth.CurrentHealth / playerHealth.MaxHealth
            : 0f;
        healthFill.style.width = new Length(healthPercent, LengthUnit.Percent);

        int seconds = (int)Math.Ceiling(RemainingSeconds);
        timeLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
        eliminationLabel.text = $"{enemiesKilled} / {activeEliminationTarget}";
        RefreshUltimateHud();
    }

    private static void ApplySupportedClassAttributes(GameObject tank)
    {
        CharacterClassDefinition definition = tank.GetComponent<TankAppearance>()?.ClassDefinition;
        bool active = definition != null && definition.GameplayEnabled;
        tank.GetComponent<TankHealth>()?.ConfigureClass(definition);
        tank.GetComponent<Drive>()?.SetClassSpeedMultiplier(active ? definition.MovementSpeedMultiplier : 1f);
        tank.GetComponent<EnemyTankMovement>()?.SetClassSpeedMultiplier(active ? definition.MovementSpeedMultiplier : 1f);
    }

    private void UpdatePlayerUltimate()
    {
        if (!roundActive || IsStartingRound || IsBattlePaused || playerHealth.IsDead ||
            PauseManager.Instance != null && PauseManager.Instance.IsPaused) return;
        playerHealth.Heal(playerUltimate.Tick(Time.unscaledDeltaTime) * playerHealth.MaxHealth);
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame))
        {
            if (playerUltimate.TryActivate())
                playerHealth.Heal(playerUltimate.ActivationHealFraction * playerHealth.MaxHealth);
        }
        playerHealth.GetComponent<Drive>()?.SetUltimateSpeedMultiplier(playerUltimate.SpeedMultiplier);
    }

    private void StopPlayerUltimate()
    {
        playerUltimate.Reset();
        if (playerHealth != null) playerHealth.SetUniqueSkillState(null);
        StopUltimateFeedback();
        if (playerHealth != null) playerHealth.GetComponent<Drive>()?.SetUltimateSpeedMultiplier(1f);
    }

    private void RefreshUltimateFeedback()
    {
        if (!roundActive || !playerUltimate.IsActive || playerHealth == null || playerHealth.IsDead)
        {
            StopUltimateFeedback();
            return;
        }

        bool paused = IsBattlePaused || PauseManager.Instance != null && PauseManager.Instance.IsPaused;
        if (!paused) ultimateVisualTime += Time.unscaledDeltaTime;
        if (ultimateScreenEffect != null)
        {
            ultimateScreenEffect.style.display = DisplayStyle.Flex;
            ultimateScreenEffect.style.opacity = .7f + .12f * Mathf.Sin(ultimateVisualTime * 3f);
            Color tint = playerUltimate.FeedbackColor;
            tint.a = .25f;
            ultimateScreenEffect.style.borderLeftColor = tint;
            ultimateScreenEffect.style.borderRightColor = tint;
            ultimateScreenEffect.style.borderTopColor = tint;
            ultimateScreenEffect.style.borderBottomColor = tint;
        }

        if (ultimateWindInstance == null && ultimateWindPrefab != null)
        {
            ultimateWindInstance = Instantiate(ultimateWindPrefab, playerHealth.transform);
            ultimateWindInstance.name = "Unique Skill Feedback";
            ultimateWindInstance.transform.SetLocalPositionAndRotation(new Vector3(0f, .7f, 0f), Quaternion.identity);
            ultimateWindInstance.transform.localScale = Vector3.one * ultimateWindScale;
            ultimateWindParticles = ultimateWindInstance.GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem particles in ultimateWindParticles)
            {
                particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = particles.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                main.maxParticles = Mathf.Min(main.maxParticles, 96);
                main.startColor = playerUltimate.FeedbackColor;
                var collision = particles.collision;
                collision.enabled = false; // A visual effect must never push a tank or block a projectile.
            }
            foreach (Collider collider in ultimateWindInstance.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
        }
        if (ultimateWindInstance == null) return;
        foreach (ParticleSystem particles in ultimateWindParticles)
        {
            var main = particles.main;
            main.startColor = playerUltimate.FeedbackColor;
        }
        ultimateWindInstance.SetActive(true);
        foreach (ParticleSystem particles in ultimateWindParticles)
        {
            if (paused && particles.isPlaying) particles.Pause(false);
            else if (!paused && !particles.isPlaying) particles.Play(false);
        }
    }

    private void StopUltimateFeedback()
    {
        ultimateVisualTime = 0f;
        if (ultimateScreenEffect != null) ultimateScreenEffect.style.display = DisplayStyle.None;
        if (ultimateWindInstance == null || !ultimateWindInstance.activeSelf) return;
        foreach (ParticleSystem particles in ultimateWindParticles)
        {
            // Ending a paused round must not let ClearBattlePause restart this cosmetic effect.
            pausedParticles.Remove(particles);
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        ultimateWindInstance.SetActive(false);
    }

    private void RefreshUltimateHud()
    {
        if (ultimateCard == null) return;
        CharacterClassDefinition definition = playerUltimate.Definition;
        bool available = playerUltimate.IsEnabled;
        ultimateNameLabel.text = definition != null ? definition.UltimateName : "Unique Skill";
        bool empoweredShot = definition != null && definition.Effect == CharacterClassDefinition.UltimateEffect.EmpoweredShot;
        ultimateStatusLabel.text = !available ? "EM PREPARAÇÃO" : playerUltimate.IsActive
            ? $"{(empoweredShot ? "PRÓXIMO TIRO" : "EM USO")} — {playerUltimate.RemainingDuration:F1} s" : playerUltimate.IsReady
                ? "SHIFT — PRONTA" : "CARREGANDO";
        float fill = playerUltimate.IsActive && definition != null
            ? playerUltimate.RemainingDuration / Mathf.Max(0.1f, definition.UltimateDurationSeconds)
            : playerUltimate.Charge / 100f;
        ultimateMask.style.height = new Length(100f * Mathf.Clamp01(fill), LengthUnit.Percent);
        Texture2D icon = definition != null ? definition.UltimateIcon : null;
        ultimateIcon.style.backgroundImage = icon != null ? new StyleBackground(icon) : new StyleBackground(StyleKeyword.None);
        ultimatePlaceholder.style.display = icon != null ? DisplayStyle.None : DisplayStyle.Flex;
        ultimateCard.EnableInClassList("ultimate-ready", playerUltimate.IsReady);
        ultimateCard.EnableInClassList("ultimate-active", playerUltimate.IsActive);
        ultimateCard.EnableInClassList("ultimate-unavailable", !available);
    }

    private static void StopCombatDamage()
    {
        CombatEffects.ClearBursts();
        foreach (Shell shell in FindObjectsByType<Shell>(FindObjectsSortMode.None))
        {
            shell.gameObject.SetActive(false);
            Destroy(shell.gameObject);
        }

        foreach (AIShell shell in FindObjectsByType<AIShell>(FindObjectsSortMode.None))
        {
            shell.gameObject.SetActive(false);
            Destroy(shell.gameObject);
        }

        foreach (ExplosionDamage explosion in FindObjectsByType<ExplosionDamage>(FindObjectsSortMode.None))
        {
            if (explosion.TryGetComponent(out SphereCollider area))
            {
                area.enabled = false;
            }
        }
    }

    private static void ClearCombatObjects()
    {
        StopCombatDamage();
        foreach (ExplosionDamage explosion in FindObjectsByType<ExplosionDamage>(FindObjectsSortMode.None))
        {
            explosion.gameObject.SetActive(false);
            Destroy(explosion.gameObject);
        }
    }
    private void ReleaseBattleCharacters() {
        if (playerAppearance != null) playerAppearance.ReleaseCharacter(); // libera o modelo do jogador
        if (enemyAppearances != null)
            foreach (TankAppearance appearance in enemyAppearances)
                if (appearance != null) appearance.ReleaseCharacter();     // libera os modelos dos inimigos
        BattleAudioController.StopCharacterVoice();                        // para e libera a voz
    }
}
