using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.Odbc;

namespace StudentRegistrationSystem
{
    public partial class Login : Form
    {
        private string connString = "DSN=StudentRegistrationDSN;";

        // Gagamitin natin itong '?' para mawala ang warnings sa Error List mo
        private TextBox? txtUsername;
        private TextBox? txtPassword;

        public Login()
        {
            InitializeComponent();
            SetupFormLayout();
        }

        private void SetupFormLayout()
        {
            this.Text = "Login";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.DarkSlateGray;

            // 1. Titulo
            Label lblTitle = new Label
            {
                Text = "STUDENT REGISTRATION SYSTEM",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(50, 30),
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2. Labels para sa Boxes (Para hindi na sila blanko!)
            Label lblUser = new Label { Text = "Username:", ForeColor = Color.White, Location = new Point(50, 90), Font = new Font("Arial", 10, FontStyle.Bold) };
            Label lblPass = new Label { Text = "Password:", ForeColor = Color.White, Location = new Point(50, 130), Font = new Font("Arial", 10, FontStyle.Bold) };

            // 3. TextBoxes
            txtUsername = new TextBox { Location = new Point(150, 90), Size = new Size(180, 25) };
            txtPassword = new TextBox { Location = new Point(150, 130), Size = new Size(180, 25), PasswordChar = '●' };

            // 4. Buttons
            Button btnLogin = new Button { Text = "LOGIN", Location = new Point(80, 200), Size = new Size(100, 40), BackColor = Color.SteelBlue, ForeColor = Color.White };
            btnLogin.Click += btnLogin_Click;

            Button btnCancel = new Button { Text = "CANCEL", Location = new Point(200, 200), Size = new Size(100, 40), BackColor = Color.Crimson, ForeColor = Color.White };
            btnCancel.Click += (s, e) => Application.Exit();

            // Dito natin ilalagay lahat sa screen
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnCancel);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            // Siguraduhin nating may laman ang boxes
            if (string.IsNullOrEmpty(txtUsername?.Text) || string.IsNullOrEmpty(txtPassword?.Text))
            {
                MessageBox.Show("Please enter credentials.");
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT FULL_NAME FROM [USERS] WHERE USERNAME=? AND [PASSWORD]=?";
                    using (OdbcCommand cmd = new OdbcCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", txtUsername.Text);
                        cmd.Parameters.AddWithValue("?", txtPassword.Text);

                        using (OdbcDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show("Welcome " + reader["FULL_NAME"].ToString());
                                new Form1().Show(); // Bubuksan ang Form1
                                this.Hide();        // Itatago ang Login
                            }
                            else
                            {
                                MessageBox.Show("Invalid Login.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }
    }
}