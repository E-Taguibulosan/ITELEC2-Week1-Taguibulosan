using Microsoft.Data.SqlClient;

namespace Week5_Midterm;

public partial class LoginForm : Form
{
    public string UserName { get; private set; } = "";

    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        if (Auth.Verify(user, txtPass.Text))
        {
            UserName = user;
            DialogResult = DialogResult.OK;
        }
        else
        {
            lblError.Text = "Invalid username or password.";
            Logger.Log("WARN", $"Failed login for user '{user}'");
        }
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        if (user == "" || txtPass.Text.Length < 8)
        {
            lblError.Text = "Enter a username and a password of at least 8 characters.";
            return;
        }
        lblError.Text = Auth.Register(user, txtPass.Text)
            ? "Account created. You can log in now."
            : "That account could not be created.";
    }
}