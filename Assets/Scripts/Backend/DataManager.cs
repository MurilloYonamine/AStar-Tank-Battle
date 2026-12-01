using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;

// Autor original: Murillo Gomes Yonamine
// Modificações anteriores: João Pedro Ribeiro Vivas (armazenamento local em JSON).
// Modificações: Hugo Marcos Santos dos Reis (integração Unity Authentication e Leaderboards).
// Data desta alteração: 01/12/2026
// O modo UGS é o padrão. O JSON local legado pode ser ativado no Inspector; ele permanece
// somente neste dispositivo e não sincroniza com o leaderboard online.

/// <summary>Gerencia autenticação, pontuações UGS e o modo local legado opcional.</summary>
public sealed class DataManager : MonoBehaviour
{
    [SerializeField] private string leaderboardId = "UmaTank_Score";
    [Header("Modo local legado (desativado por padrão)")]
    [Tooltip("Ative para usar contas e pontuação locais em JSON. Convidados continuam usando UGS.")]
    [SerializeField] private bool useLocalJsonStore;
    private const string LocalFileName = "tank_gamers_local.json";
    private LocalGameStore localStore;
    private bool localSessionActive;
    private int localSessionPlayerId;
    public string Token { get; private set; }

    [Serializable]
    public class RankingEntry
    {
        public int jogador_id;
        public string playerId;
        public string jogador_nome;
        public double duracao_segundos; // Campo legado, usado no modo JSON antigo.
        public int score;
        public int posicao;
    }

    [Serializable]
    public class RankingResponse
    {
        public RankingEntry[] ranking;
        public string error;
        public bool comparacao_recorde_disponivel;
        public double recorde_anterior_segundos;
    }

    private Task initializeTask;
    private int loginRequestId;
    public string jsonData;
    public delegate void OnDataLoaded(string jsonData);
    public static event OnDataLoaded onDataLoaded;

    private void Awake() => DontDestroyOnLoad(gameObject);

    private LocalGameStore Store
    {
        get
        {
            if (localStore == null)
                localStore = new LocalGameStore(Path.Combine(Application.persistentDataPath, LocalFileName));
            return localStore;
        }
    }

    private Task EnsureInitializedAsync()
    {
        if (UnityServices.State == ServicesInitializationState.Initialized) return Task.CompletedTask;
        if (initializeTask == null) initializeTask = UnityServices.InitializeAsync();
        return initializeTask;
    }

    /// <summary>
    /// Entra com usuário e senha. O modo selecionado define se a conta é verificada
    /// pelo Unity Authentication ou pelo banco JSON local.
    /// </summary>
    public void Login(string username, string password, Action<PlayerData, string> completed)
    {
        int request = ++loginRequestId;
        if (useLocalJsonStore)
        {
            ClearLocalSession();
            StartCoroutine(LocalLoginRoutine(username, password, request, completed));
            return;
        }
        ClearLocalSession();
        _ = LoginAsync(username, password, request, completed);
    }

    private IEnumerator LocalLoginRoutine(string email, string password, int request,
        Action<PlayerData, string> completed)
    {
        yield return null;
        if (request != loginRequestId) yield break;
        LocalGameStore.PlayerRecord account = Store.Authenticate(email, password);
        if (account == null)
        {
            completed?.Invoke(null, "E-mail ou senha incorretos.");
            yield break;
        }
        localSessionActive = true;
        localSessionPlayerId = account.id;
        Token = Guid.NewGuid().ToString("N");
        completed?.Invoke(new PlayerData(account.id, account.name, account.email, null, account.pontos,
            account.created_at, account.updated_at), null);
    }

    private async Task LoginAsync(string username, string password, int request, Action<PlayerData, string> completed)
    {
        try
        {
            await EnsureInitializedAsync();
            if (AuthenticationService.Instance.IsSignedIn) AuthenticationService.Instance.SignOut();
            AuthenticationService.Instance.SwitchProfile("account");
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            if (request != loginRequestId) return;
            string nickname = await AuthenticationService.Instance.GetPlayerNameAsync();
            completed?.Invoke(BuildPlayer(nickname), null);
        }
        catch (Exception ex)
        {
            if (request == loginRequestId) completed?.Invoke(null, FriendlyError(ex));
        }
    }

    /// <summary>Entra como convidado anônimo usando Unity Authentication.</summary>
    public void SignInAsGuest(Action<PlayerData, string> completed)
    {
        int request = ++loginRequestId;
        ClearLocalSession();
        _ = SignInAsGuestAsync(request, completed);
    }

    private async Task SignInAsGuestAsync(
     int request,
     Action<PlayerData, string> completed)
    {
        try
        {
            await EnsureInitializedAsync();

            if (AuthenticationService.Instance.IsSignedIn)
                AuthenticationService.Instance.SignOut();

            AuthenticationService.Instance.SwitchProfile("guest");
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

            if (request != loginRequestId) return;

            string nickname = await AuthenticationService.Instance.GetPlayerNameAsync();
            completed?.Invoke(BuildPlayer(nickname), null);
        }
        catch (Exception ex)
        {
            if (request == loginRequestId)
                completed?.Invoke(null, FriendlyError(ex));
        }
    }

    /// <summary>Cancela uma tentativa pendente e encerra a sessão atual.</summary>
    public void CancelLogin()
    {
        loginRequestId++;
        ClearLocalSession();
        if (UnityServices.State == ServicesInitializationState.Initialized &&
            AuthenticationService.Instance.IsSignedIn)
            AuthenticationService.Instance.SignOut();
    }

    /// <summary>Cria uma conta no provedor ativo; no modo local, salva os dados no JSON.</summary>
    public void SaveData(string nickname, string username, string password, int score,
        Action<bool, string> completed = null)
    {
        if (useLocalJsonStore)
        {
            StartCoroutine(RegisterLocalRoutine(nickname, username, password, score, completed));
            return;
        }
        _ = RegisterAsync(nickname, username, password, completed);
    }

    private IEnumerator RegisterLocalRoutine(string nickname, string email, string password, int score,
        Action<bool, string> completed)
    {
        yield return null;
        string error = Store.Register(nickname, email, password, score);
        if (error != null) Debug.LogError(error);
        completed?.Invoke(error == null, error);
    }

    private async Task RegisterAsync(string nickname, string username, string password,
        Action<bool, string> completed)
    {
        try
        {
            ClearLocalSession();
            await EnsureInitializedAsync();
            if (AuthenticationService.Instance.IsSignedIn) AuthenticationService.Instance.SignOut();
            AuthenticationService.Instance.SwitchProfile("account");
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            string safeNickname = RemoveWhitespace(nickname);
            if (string.IsNullOrWhiteSpace(safeNickname)) safeNickname = "Jogador";
            if (safeNickname.Length > 50) safeNickname = safeNickname.Substring(0, 50);
            await AuthenticationService.Instance.UpdatePlayerNameAsync(safeNickname);
            completed?.Invoke(true, null);
        }
        catch (Exception ex)
        {
            completed?.Invoke(false, FriendlyError(ex));
        }
    }

    private static PlayerData BuildPlayer(string nickname)
    {
        // The Unity Player ID is the authoritative identifier; id remains only for legacy APIs.
        return new PlayerData(0, nickname, "", null, 0, null, null)
        {
            playerId = AuthenticationService.Instance.PlayerId
        };
    }

    /// <summary>
    /// Salva o resultado da partida. Contas locais gravam o histórico completo no JSON;
    /// convidados e contas UGS enviam a pontuação ao leaderboard.
    /// </summary>
    public void SaveMatch(int playerId, string matchId, DateTime startedUtc, DateTime finishedUtc,
        double durationSeconds, string outcome, int score, int enemiesKilled, Action<bool, string> completed)
    {
        if (localSessionActive)
        {
            StartCoroutine(SaveLocalMatchRoutine(playerId, matchId, startedUtc, finishedUtc,
                durationSeconds, outcome, score, enemiesKilled, completed));
            return;
        }
        _ = SaveScoreAsync(score, completed);
    }

    private IEnumerator SaveLocalMatchRoutine(int playerId, string matchId, DateTime startedUtc,
        DateTime finishedUtc, double durationSeconds, string outcome, int score, int enemiesKilled,
        Action<bool, string> completed)
    {
        if (!IsLocalSession(playerId))
        {
            completed?.Invoke(false, "Sessão local inválida. Entre novamente para salvar a partida.");
            yield break;
        }
        yield return null;
        string error = Store.SaveMatch(playerId, matchId, startedUtc, finishedUtc, durationSeconds,
            outcome, score, enemiesKilled, out int savedMatchId, out bool alreadySaved);
        if (error == null)
        {
            if (alreadySaved) Debug.Log("Partida " + matchId + " já estava salva; reenvio ignorado.");
            completed?.Invoke(true, null);
        }
        else
        {
            Debug.LogError("Erro ao salvar partida local: " + error);
            completed?.Invoke(false, error);
        }
    }

    private async Task SaveScoreAsync(int score, Action<bool, string> completed)
    {
        try
        {
            await EnsureInitializedAsync();
            RequireSignedIn();
            if (string.IsNullOrWhiteSpace(leaderboardId))
                throw new InvalidOperationException("Configure o ID do leaderboard no componente DataManager.");
            await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardId, Math.Max(0, score));
            completed?.Invoke(true, null);
        }
        catch (Exception ex)
        {
            completed?.Invoke(false, FriendlyError(ex));
        }
    }

    /// <summary>Carrega o Top 10 do backend associado à sessão atual.</summary>
    public void LoadRanking(int playerId, Action<RankingEntry[], string> completed)
    {
        if (localSessionActive)
        {
            StartCoroutine(LoadLocalRankingRoutine(playerId,
                (response, error) => completed?.Invoke(response?.ranking, error)));
            return;
        }
        _ = LoadRankingAsync(completed);
    }

    /// <summary>Carrega o ranking e, no modo local, permite comparar a partida recém-salva.</summary>
    public void LoadMatchRanking(int playerId, string matchId, Action<RankingResponse, string> completed)
    {
        if (localSessionActive)
        {
            StartCoroutine(LoadLocalRankingRoutine(playerId, completed));
            return;
        }
        _ = LoadMatchRankingAsync(completed);
    }

    private IEnumerator LoadLocalRankingRoutine(int playerId, Action<RankingResponse, string> completed)
    {
        if (!IsLocalSession(playerId))
        {
            completed?.Invoke(null, "Entre na conta local para consultar o ranking.");
            yield break;
        }
        yield return null;
        RankingEntry[] entries = Store.BuildScoreRanking();
        completed?.Invoke(new RankingResponse
        {
            ranking = entries,
            error = "",
            comparacao_recorde_disponivel = false
        }, null);
    }

    private async Task LoadMatchRankingAsync(Action<RankingResponse, string> completed)
    {
        try
        {
            RankingEntry[] entries = await FetchRankingAsync();
            completed?.Invoke(new RankingResponse
            {
                ranking = entries,
                comparacao_recorde_disponivel = false
            }, null);
        }
        catch (Exception ex)
        {
            completed?.Invoke(null, FriendlyError(ex));
        }
    }

    private async Task LoadRankingAsync(Action<RankingEntry[], string> completed)
    {
        try { completed?.Invoke(await FetchRankingAsync(), null); }
        catch (Exception ex) { completed?.Invoke(null, FriendlyError(ex)); }
    }

    private async Task<RankingEntry[]> FetchRankingAsync()
    {
        await EnsureInitializedAsync();
        RequireSignedIn();
        if (string.IsNullOrWhiteSpace(leaderboardId))
            throw new InvalidOperationException("Configure o ID do leaderboard no componente DataManager.");

        var response = await LeaderboardsService.Instance.GetScoresAsync(
            leaderboardId, new GetScoresOptions { Limit = 10 });
        var rowsProperty = response.GetType().GetProperty("Results", BindingFlags.Public | BindingFlags.Instance);
        var rows = rowsProperty?.GetValue(response) as IEnumerable;
        var result = new List<RankingEntry>();
        if (rows == null) return result.ToArray();

        foreach (object row in rows)
        {
            double value = ReadNumber(row, "Score");
            result.Add(new RankingEntry
            {
                playerId = ReadText(row, "PlayerId"),
                jogador_nome = ReadText(row, "PlayerName"),
                score = (int)Math.Round(value),
                posicao = (int)ReadNumber(row, "Rank") + 1,
                duracao_segundos = value
            });
        }
        return result.ToArray();
    }

    private static double ReadNumber(object instance, string propertyName)
    {
        object value = instance?.GetType().GetProperty(propertyName)?.GetValue(instance);
        return value == null ? 0 : Convert.ToDouble(value);
    }

    private static string ReadText(object instance, string propertyName) =>
        instance?.GetType().GetProperty(propertyName)?.GetValue(instance)?.ToString() ?? "Jogador";

    private static void RequireSignedIn()
    {
        if (!AuthenticationService.Instance.IsSignedIn)
            throw new InvalidOperationException("Entre como convidado ou com usuário e senha para acessar o leaderboard.");
    }

    /// <summary>Inicializa UGS ou publica a lista legada de contas locais em JSON.</summary>
    public void LoadData()
    {
        if (useLocalJsonStore)
        {
            StartCoroutine(LoadDataRoutine());
            return;
        }
        _ = EnsureInitializedAsync();
    }

    private IEnumerator LoadDataRoutine()
    {
        yield return null;
        jsonData = Store.ExportPlayersJson();
        onDataLoaded?.Invoke(jsonData);
        Debug.Log("Dados locais carregados: " + jsonData);
    }

    public void UpdatePlayerData(int id, string playerName, string email, string password, int score)
    {
        if (!IsLocalSession(id))
        {
            Debug.LogWarning("UpdatePlayerData só está disponível para uma sessão do modo JSON local.");
            return;
        }
        string error = Store.UpdatePlayer(id, playerName, score);
        if (error != null) Debug.LogError("Erro ao atualizar dados locais: " + error);
        else Debug.Log("Dados locais atualizados.");
    }

    [ContextMenu("JSON local/Mostrar caminho do arquivo")]
    private void LogLocalDataPath() => Debug.Log("Arquivo JSON local: " + Store.FilePath);

    [ContextMenu("JSON local/Apagar banco (cuidado!)")]
    private void DeleteLocalDatabase()
    {
        Store.ResetAll();
        ClearLocalSession();
        Debug.LogWarning("Banco JSON local apagado: " + Store.FilePath);
    }

    private bool IsLocalSession(int playerId) =>
        localSessionActive && !string.IsNullOrEmpty(Token) && playerId == localSessionPlayerId;

    private void ClearLocalSession()
    {
        localSessionActive = false;
        localSessionPlayerId = 0;
        Token = null;
    }

    private static string RemoveWhitespace(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Jogador";
        var chars = value.ToCharArray();
        var result = new System.Text.StringBuilder(chars.Length);
        foreach (char ch in chars) if (!char.IsWhiteSpace(ch)) result.Append(ch);
        return result.ToString();
    }

    private static string FriendlyError(Exception ex)
    {
        Debug.LogWarning("Unity Gaming Services: " + ex);
        return ex is InvalidOperationException ? ex.Message : "Não foi possível concluir. Confira sua conexão e os dados e tente novamente.";
    }
}
