
using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using CoachDesk.Data;
using CoachDesk.Models;
using CoachDesk.Security;

namespace CoachDesk;

public partial class MainWindow : Window
{
    private async void OpenTraining(
    object? sender, RoutedEventArgs e)
{
    if (_coachId is not long coachId)
        return;

    var window = new TrainingWindow(coachId);

    await window.ShowDialog(this);
}
    private readonly AuthenticationService _auth = new();

    private readonly ClientRepository _clients = new();

    private long? _coachId;

    private bool _needsSetup;

    public MainWindow()
    {
        InitializeComponent();
        ConfigureLogin();
        
    }

    private void ConfigureLogin()
    {
        _needsSetup = _auth.NeedsSetup();

        AccountName.IsVisible = _needsSetup;

        LoginTitle.Text = _needsSetup
            ? "Create your account."
            : "Welcome back.";

        AuthButton.Content = _needsSetup
            ? "Create coach account"
            : "Sign in";

        LoginStatus.Text = _needsSetup
            ? "Choose a password of at least 12 characters."
            : "";
    }

    private void Authenticate(
        object? sender, RoutedEventArgs e)
    {
        string email = LoginEmail.Text?.Trim() ?? "";
        string password = LoginPassword.Text ?? "";

        try
        {
            long? userId;

            if (_needsSetup)
            {
                userId = _auth.CreateFirstCoach(
                    AccountName.Text ?? "",
                    email,
                    password
                );
            }
            else
            {
                userId = _auth.SignIn(email, password);
            }

            if (userId is null)
            {
                LoginStatus.Text =
                    "Invalid email or password.";

                return;
            }

            _coachId = userId;

            LoginPassword.Text = "";
            LoginStatus.Text = "";

            RefreshClients();

            LoginPanel.IsVisible = false;
            WorkspacePanel.IsVisible = true;
        }
        catch (Exception ex)
        {
            _coachId = null;
            LoginStatus.Text = ex.Message;
        }
    }

    private void RefreshClients()
    {
        if (_coachId is not long coachId)
            return;

        ClientList.ItemsSource =
            _clients.GetAll(coachId);

        ClearForm();
    }

    private void SelectClient(
        object? sender, SelectionChangedEventArgs e)
    {
        if (ClientList.SelectedItem is Client client)
        {
            NameInput.Text = client.FullName;
            EmailInput.Text = client.Email ?? "";
            PhoneInput.Text = client.Phone ?? "";

            ConfirmDelete.IsChecked = false;
            ClientStatus.Text = "";
        }
    }

    private void SaveClient(
        object? sender, RoutedEventArgs e)
    {
        if (_coachId is not long coachId)
            return;

        string name = NameInput.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            ClientStatus.Text = "Full name is required.";
            return;
        }

        var client = new Client
        {
            FullName = name,
            Email = EmailInput.Text?.Trim(),
            Phone = PhoneInput.Text?.Trim(),
            CoachUserID = coachId
        };

        try
        {
            if (ClientList.SelectedItem is Client selected)
            {
                client.ClientID = selected.ClientID;

                if (!_clients.Update(client, coachId))
                {
                    ClientStatus.Text = "Update failed.";
                    return;
                }

                RefreshClients();
                ClientStatus.Text = "Client updated.";
            }
            else
            {
                _clients.Add(client, coachId);

                RefreshClients();
                ClientStatus.Text = "Client created.";
            }
        }
        catch (Exception ex)
        {
            ClientStatus.Text = ex.Message;
        }
    }

    private void NewClient(
        object? sender, RoutedEventArgs e)
    {
        ClearForm();
        ClientStatus.Text = "Enter new client details.";
    }

    private void DeleteClient(
        object? sender, RoutedEventArgs e)
    {
        if (_coachId is not long coachId)
            return;

        if (ClientList.SelectedItem is not Client client)
        {
            ClientStatus.Text = "Select a client first.";
            return;
        }

        if (ConfirmDelete.IsChecked != true)
        {
            ClientStatus.Text = "Confirm deletion first.";
            return;
        }

        try
        {
            bool deleted =
                _clients.Delete(client.ClientID, coachId);

            RefreshClients();

            ClientStatus.Text = deleted
                ? "Client deleted."
                : "Client could not be deleted.";
        }
        catch (SqliteException ex)
            when (ex.SqliteErrorCode == 19)
        {
            ClientStatus.Text =
                "This client has related records.";
        }
        catch (Exception ex)
        {
            ClientStatus.Text = ex.Message;
        }
    }

    private void ClearForm()
    {
        ClientList.SelectedItem = null;

        NameInput.Text = "";
        EmailInput.Text = "";
        PhoneInput.Text = "";

        ConfirmDelete.IsChecked = false;
    }

    private void SignOut(
        object? sender, RoutedEventArgs e)
    {
        _coachId = null;

        ClientList.ItemsSource = null;

        ClearForm();

        ClientStatus.Text = "";
        LoginEmail.Text = "";
        LoginPassword.Text = "";
        AccountName.Text = "";

        WorkspacePanel.IsVisible = false;
        LoginPanel.IsVisible = true;

        ConfigureLogin();
    }
}
