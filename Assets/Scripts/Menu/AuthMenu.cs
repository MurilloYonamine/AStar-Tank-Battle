using UnityEngine.UIElements;

/// <summary>Unity Authentication login, registration and guest entry.</summary>
public class AuthMenu : IMenu
{
    private VisualElement playScreen, loginContainer, registerContainer;
    private TextField loginUsername, loginPassword, registerNickname, registerUsername, registerPassword;
    private Label loginError, registerError;
    private Button playBack, guestButton, openRegister, loginButton, registerBack, registerSubmit;
    private MenuManager menuManager;
    private DataManager dataManager;
    private bool loginPending, registerPending;

    public void Initialize(VisualElement root, MenuManager manager, DataManager backend)
    {
        menuManager = manager;
        dataManager = backend;
        playScreen = root.Q<VisualElement>("PlayScreen");
        loginContainer = root.Q<VisualElement>("LoginContainer");
        registerContainer = root.Q<VisualElement>("RegisterContainer");
        loginUsername = root.Q<TextField>("LoginEmailField");
        loginPassword = root.Q<TextField>("LoginPasswordField");
        loginError = root.Q<Label>("LoginError");
        registerNickname = root.Q<TextField>("RegisterNameField");
        registerUsername = root.Q<TextField>("RegisterEmailField");
        registerPassword = root.Q<TextField>("RegisterPasswordField");
        registerError = root.Q<Label>("RegisterError");
        playBack = root.Q<Button>("PlayBackButton");
        guestButton = root.Q<Button>("SkipLoginButton");
        openRegister = root.Q<Button>("OpenRegisterButton");
        loginButton = root.Q<Button>("StartButton");
        registerBack = root.Q<Button>("RegisterBackButton");
        registerSubmit = root.Q<Button>("RegisterSubmitButton");

        guestButton.text = "CONVIDADO";
        playBack.clicked += OnPlayBack;
        guestButton.clicked += OnGuest;
        openRegister.clicked += OnOpenRegister;
        loginButton.clicked += OnLogin;
        registerBack.clicked += OnRegisterBack;
        registerSubmit.clicked += OnRegister;
        loginUsername.RegisterValueChangedCallback(OnFieldChanged);
        loginPassword.RegisterValueChangedCallback(OnFieldChanged);
        registerNickname.RegisterValueChangedCallback(OnFieldChanged);
        registerUsername.RegisterValueChangedCallback(OnFieldChanged);
        registerPassword.RegisterValueChangedCallback(OnFieldChanged);
    }

    public void Dispose()
    {
        playBack.clicked -= OnPlayBack;
        guestButton.clicked -= OnGuest;
        openRegister.clicked -= OnOpenRegister;
        loginButton.clicked -= OnLogin;
        registerBack.clicked -= OnRegisterBack;
        registerSubmit.clicked -= OnRegister;
        loginUsername.UnregisterValueChangedCallback(OnFieldChanged);
        loginPassword.UnregisterValueChangedCallback(OnFieldChanged);
        registerNickname.UnregisterValueChangedCallback(OnFieldChanged);
        registerUsername.UnregisterValueChangedCallback(OnFieldChanged);
        registerPassword.UnregisterValueChangedCallback(OnFieldChanged);
    }

    public void Show()
    {
        playScreen.style.display = DisplayStyle.Flex;
        loginContainer.style.display = DisplayStyle.Flex;
        registerContainer.style.display = DisplayStyle.None;
        loginError.style.display = DisplayStyle.None;
        loginUsername.schedule.Execute(() => loginUsername.Focus()).StartingIn(100);
    }

    public void Hide()
    {
        playScreen.style.display = DisplayStyle.None;
        loginError.style.display = DisplayStyle.None;
        registerError.style.display = DisplayStyle.None;
    }

    private void OnOpenRegister()
    {
        if (loginPending) { loginPending = false; dataManager.CancelLogin(); }
        loginContainer.style.display = DisplayStyle.None;
        registerContainer.style.display = DisplayStyle.Flex;
        registerNickname.schedule.Execute(() => registerNickname.Focus()).StartingIn(100);
    }

    private void OnRegisterBack()
    {
        if (registerPending) return;
        registerContainer.style.display = DisplayStyle.None;
        loginContainer.style.display = DisplayStyle.Flex;
        loginUsername.schedule.Execute(() => loginUsername.Focus()).StartingIn(100);
    }

    private void OnPlayBack()
    {
        loginPending = false;
        dataManager.CancelLogin();
        loginButton.SetEnabled(true);
        guestButton.SetEnabled(true);
        menuManager.OpenMainMenu();
    }

    private void OnLogin()
    {
        if (loginPending) return;
        string username = loginUsername.value.Trim();
        string password = loginPassword.value;
        if (string.IsNullOrWhiteSpace(username)) { ShowLoginError("Informe seu usuário."); loginUsername.Focus(); return; }
        if (string.IsNullOrEmpty(password)) { ShowLoginError("Informe sua senha."); loginPassword.Focus(); return; }
        loginPending = true;
        loginButton.SetEnabled(false);
        guestButton.SetEnabled(false);
        loginError.text = "Autenticando...";
        loginError.style.display = DisplayStyle.Flex;
        dataManager.Login(username, password, OnAuthenticated);
    }

    private void OnGuest()
    {
        if (loginPending || registerPending) return;
        loginPending = true;
        loginButton.SetEnabled(false);
        guestButton.SetEnabled(false);
        loginError.text = "Entrando como convidado...";
        loginError.style.display = DisplayStyle.Flex;
        dataManager.SignInAsGuest(OnAuthenticated);
    }

    private void OnAuthenticated(PlayerData player, string error)
    {
        if (!loginPending) return;
        loginPending = false;
        loginButton.SetEnabled(true);
        guestButton.SetEnabled(true);
        if (player == null) { ShowLoginError(error); return; }
        Hide();
        loginPassword.value = "";
        GameManager.Instance.StartGame(player);
    }

    private void OnRegister()
    {
        if (registerPending) return;
        string nickname = registerNickname.value.Trim();
        string username = registerUsername.value.Trim();
        string password = registerPassword.value;
        if (string.IsNullOrWhiteSpace(nickname)) { ShowRegisterError("Informe um apelido."); registerNickname.Focus(); return; }
        if (!ValidUsername(username)) { ShowRegisterError("Use 3–20 caracteres: letras, números, ponto, hífen, @ ou _."); registerUsername.Focus(); return; }
        if (!ValidPassword(password)) { ShowRegisterError("Use de 8 a 30 caracteres, com maiúscula, minúscula, número e símbolo."); registerPassword.Focus(); return; }

        registerPending = true;
        registerSubmit.SetEnabled(false);
        registerBack.SetEnabled(false);
        registerError.text = "Criando conta Unity...";
        registerError.style.display = DisplayStyle.Flex;
        dataManager.SaveData(nickname, username, password, 0, (success, error) =>
        {
            registerPending = false;
            registerSubmit.SetEnabled(true);
            registerBack.SetEnabled(true);
            if (!success) { ShowRegisterError(error); return; }
            registerPassword.value = "";
            registerContainer.style.display = DisplayStyle.None;
            loginContainer.style.display = DisplayStyle.Flex;
            loginUsername.value = username;
            loginError.text = "Cadastro realizado. Entre com seu usuário e senha.";
            loginError.style.display = DisplayStyle.Flex;
            loginPassword.schedule.Execute(() => loginPassword.Focus()).StartingIn(100);
        });
    }

    private void ShowLoginError(string message)
    {
        menuManager.PlayErrorSound();
        loginError.text = message;
        loginError.style.display = DisplayStyle.Flex;
    }

    private void ShowRegisterError(string message)
    {
        menuManager.PlayErrorSound();
        registerError.text = message;
        registerError.style.display = DisplayStyle.Flex;
    }

    private static bool ValidUsername(string value)
    {
        if (value.Length < 3 || value.Length > 20) return false;
        foreach (char c in value)
            if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ||
                  c == '.' || c == '-' || c == '@' || c == '_')) return false;
        return true;
    }

    private static bool ValidPassword(string value)
    {
        if (value.Length < 8 || value.Length > 30) return false;
        bool lower = false, upper = false, digit = false, symbol = false;
        foreach (char c in value)
        {
            lower |= char.IsLower(c);
            upper |= char.IsUpper(c);
            digit |= char.IsDigit(c);
            symbol |= !char.IsLetterOrDigit(c);
        }
        return lower && upper && digit && symbol;
    }

    private void OnFieldChanged(ChangeEvent<string> evt)
    {
        loginError.style.display = DisplayStyle.None;
        registerError.style.display = DisplayStyle.None;
    }
}
