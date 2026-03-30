using System;
using System.Windows.Forms;
using System.Data.Odbc;
using System.Data;
using System.Drawing.Printing;
using System.Drawing;  // Add this for Drawing namespace

namespace StudentRegistrationSystem
{
    public partial class Form1 : Form
    {
        // 1. Connection string and data management variables
        string connString = "DSN=StudentRegistrationDSN;";
        PrintDocument studentPrintDoc = new PrintDocument();
        DataTable dtStudents = new DataTable();
        int pos = 0;

        // Add these controls to your form in designer
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblResultCount;

        public Form1()
        {
            InitializeComponent();
            studentPrintDoc.PrintPage += new PrintPageEventHandler(studentPrintDoc_PrintPage);

            // Initialize search controls (you need to add these in designer or programmatically)
            InitializeSearchControls();

            LoadData(); // Load data on startup
        }

        private void InitializeSearchControls()
        {
            // If you haven't added these controls in designer, create them programmatically
            // You can remove this method if you already added them in the designer

            // Check if controls already exist, if not create them
            if (txtSearch == null)
            {
                txtSearch = new TextBox();
                txtSearch.Location = new System.Drawing.Point(500, 20);
                txtSearch.Size = new System.Drawing.Size(200, 20);
                txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
                this.Controls.Add(txtSearch);
            }

            if (btnSearch == null)
            {
                btnSearch = new Button();
                btnSearch.Text = "Search";
                btnSearch.Location = new System.Drawing.Point(710, 18);
                btnSearch.Size = new System.Drawing.Size(75, 23);
                btnSearch.Click += new EventHandler(btnSearch_Click);
                this.Controls.Add(btnSearch);
            }

            if (lblResultCount == null)
            {
                lblResultCount = new Label();
                lblResultCount.Text = "Found: 0 record(s)";
                lblResultCount.Location = new System.Drawing.Point(500, 45);
                lblResultCount.Size = new System.Drawing.Size(200, 20);
                this.Controls.Add(lblResultCount);
            }
        }

        private void LoadData()
        {
            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    dtStudents.Clear();
                    // Joining TBL_STUDENTS to TBL_ENROLLMENT_STATUS
                    string query = "SELECT s.*, r.YEAR_LEVEL, r.SEMESTER FROM TBL_STUDENTS s " +
                                   "LEFT JOIN TBL_ENROLLMENT_STATUS r ON s.STUDENT_ID = r.STUDENT_ID";
                    OdbcDataAdapter da = new OdbcDataAdapter(query, conn);
                    da.Fill(dtStudents);
                    if (dtStudents.Rows.Count > 0) ShowRow(pos);

                    // Update result count
                    UpdateResultCount();
                }
                catch (Exception ex) { MessageBox.Show("Data Load Error: " + ex.Message); }
            }
        }

        private void ShowRow(int index)
        {
            if (dtStudents != null && dtStudents.Rows.Count > 0 && index >= 0 && index < dtStudents.Rows.Count)
            {
                DataRow r = dtStudents.Rows[index];
                txtStudentID.Text = r["STUDENT_ID"].ToString();
                txtFirstName.Text = r["FIRST_NAME"].ToString();
                txtLastName.Text = r["LAST_NAME"].ToString();
                txtPhoneNumber.Text = r["PHONE"].ToString();
                txtEmail.Text = r["EMAIL"].ToString();
                txtBalance.Text = r["BALANCE"].ToString();
                // Note: txtEnrollment is usually a display-only field or a DatePicker
                txtEnrollmentDate.Text = r["ENROLLMENT_DATE"].ToString();
            }
        }

        // ==================== SEARCH FUNCTIONALITY ====================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Search by name, course, or email
                    string query = @"SELECT s.*, r.YEAR_LEVEL, r.SEMESTER 
                                    FROM TBL_STUDENTS s 
                                    LEFT JOIN TBL_ENROLLMENT_STATUS r ON s.STUDENT_ID = r.STUDENT_ID
                                    WHERE s.FIRST_NAME LIKE ? 
                                       OR s.LAST_NAME LIKE ? 
                                       OR s.EMAIL LIKE ?
                                       OR r.YEAR_LEVEL LIKE ?
                                       OR r.SEMESTER LIKE ?";

                    OdbcCommand cmd = new OdbcCommand(query, conn);
                    string searchPattern = "%" + searchTerm + "%";
                    cmd.Parameters.AddWithValue("?", searchPattern);
                    cmd.Parameters.AddWithValue("?", searchPattern);
                    cmd.Parameters.AddWithValue("?", searchPattern);
                    cmd.Parameters.AddWithValue("?", searchPattern);
                    cmd.Parameters.AddWithValue("?", searchPattern);

                    OdbcDataAdapter da = new OdbcDataAdapter(cmd);
                    DataTable searchResults = new DataTable();
                    da.Fill(searchResults);

                    if (searchResults.Rows.Count > 0)
                    {
                        // Display results in a dialog
                        ShowSearchResults(searchResults, searchTerm);
                    }
                    else
                    {
                        MessageBox.Show($"No records found matching: '{searchTerm}'",
                            "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowSearchResults(DataTable results, string searchTerm)
        {
            // Create a new form to display search results
            Form searchForm = new Form();
            searchForm.Text = $"Search Results: {results.Rows.Count} record(s) found for '{searchTerm}'";
            searchForm.Size = new System.Drawing.Size(800, 500);
            searchForm.StartPosition = FormStartPosition.CenterParent;

            // Create DataGridView to show results
            DataGridView dgvResults = new DataGridView();
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ReadOnly = true;
            dgvResults.AllowUserToAddRows = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.MultiSelect = false;

            // Set the data source
            dgvResults.DataSource = results;

            // Optional: Format certain columns
            if (dgvResults.Columns.Contains("BALANCE"))
                dgvResults.Columns["BALANCE"].DefaultCellStyle.Format = "C";

            // Add double-click event to load selected record
            dgvResults.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    DataRowView selectedRow = (DataRowView)dgvResults.Rows[e.RowIndex].DataBoundItem;
                    LoadStudentRecord(selectedRow["STUDENT_ID"].ToString());
                    searchForm.Close();
                }
            };

            // Add panel for buttons
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 40;

            Button btnSelect = new Button();
            btnSelect.Text = "Select Record";
            btnSelect.Size = new System.Drawing.Size(100, 30);
            btnSelect.Location = new System.Drawing.Point(10, 5);
            btnSelect.Click += (sender, e) =>
            {
                if (dgvResults.SelectedRows.Count > 0)
                {
                    DataRowView selectedRow = (DataRowView)dgvResults.SelectedRows[0].DataBoundItem;
                    LoadStudentRecord(selectedRow["STUDENT_ID"].ToString());
                    searchForm.Close();
                }
                else
                {
                    MessageBox.Show("Please select a record first.", "Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new System.Drawing.Size(100, 30);
            btnClose.Location = new System.Drawing.Point(120, 5);
            btnClose.Click += (sender, e) => searchForm.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnSelect, btnClose });

            // Add controls to form
            searchForm.Controls.Add(dgvResults);
            searchForm.Controls.Add(buttonPanel);

            // Set form icon and show as dialog
            searchForm.ShowDialog(this);
        }

        private void LoadStudentRecord(string studentId)
        {
            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT s.*, r.YEAR_LEVEL, r.SEMESTER 
                                    FROM TBL_STUDENTS s 
                                    LEFT JOIN TBL_ENROLLMENT_STATUS r ON s.STUDENT_ID = r.STUDENT_ID
                                    WHERE s.STUDENT_ID = ?";

                    OdbcCommand cmd = new OdbcCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", studentId);

                    OdbcDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtStudentID.Text = dr["STUDENT_ID"].ToString();
                        txtFirstName.Text = dr["FIRST_NAME"].ToString();
                        txtLastName.Text = dr["LAST_NAME"].ToString();
                        txtPhoneNumber.Text = dr["PHONE"].ToString();
                        txtEmail.Text = dr["EMAIL"].ToString();
                        txtBalance.Text = dr["BALANCE"].ToString();
                        txtEnrollmentDate.Text = dr["ENROLLMENT_DATE"].ToString();

                        // Update the position in the main DataTable
                        for (int i = 0; i < dtStudents.Rows.Count; i++)
                        {
                            if (dtStudents.Rows[i]["STUDENT_ID"].ToString() == studentId)
                            {
                                pos = i;
                                break;
                            }
                        }

                        MessageBox.Show($"Loaded record for: {txtFirstName.Text} {txtLastName.Text}",
                            "Record Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading record: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();

            if (dtStudents != null && dtStudents.Rows.Count > 0)
            {
                DataView dv = dtStudents.DefaultView;

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    dv.RowFilter = string.Format("FIRST_NAME LIKE '%{0}%' OR LAST_NAME LIKE '%{0}%' OR EMAIL LIKE '%{0}%' OR YEAR_LEVEL LIKE '%{0}%' OR SEMESTER LIKE '%{0}%'",
                        searchTerm.Replace("'", "''"));
                }
                else
                {
                    dv.RowFilter = "";
                }

                int resultCount = dv.Count;
                lblResultCount.Text = $"Found: {resultCount} record(s)";

                if (resultCount > 0)
                {
                    // Show first result
                    DataRowView firstResult = dv[0];
                    // Update current position to first result
                    for (int i = 0; i < dtStudents.Rows.Count; i++)
                    {
                        if (dtStudents.Rows[i]["STUDENT_ID"].ToString() == firstResult["STUDENT_ID"].ToString())
                        {
                            pos = i;
                            ShowRow(pos);
                            break;
                        }
                    }
                }
            }
        }

        private void UpdateResultCount()
        {
            if (dtStudents != null)
            {
                lblResultCount.Text = $"Total: {dtStudents.Rows.Count} record(s)";
            }
        }

        // ==================== ACTIONS ====================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            // 1. CONFIRMATION POP-UP
            string confirmMsg = $"Add new student?\nName: {txtFirstName.Text} {txtLastName.Text}\n" +
                               $"Email: {txtEmail.Text}\nPhone: {txtPhoneNumber.Text}\nBalance: ?{txtBalance.Text}";

            DialogResult dialogResult = MessageBox.Show(confirmMsg, "Confirm Add Student",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                using (OdbcConnection conn = new OdbcConnection(connString))
                {
                    try
                    {
                        conn.Open();
                        // 2. CONVERT BALANCE (Fixes nvarchar to numeric error)
                        decimal balanceValue = 0;
                        decimal.TryParse(txtBalance.Text, out balanceValue);

                        // 3. INSERT INTO TBL_STUDENTS
                        string sql1 = "INSERT INTO TBL_STUDENTS (STUDENT_ID, FIRST_NAME, LAST_NAME, PHONE, EMAIL, BALANCE, ENROLLMENT_DATE) VALUES (?, ?, ?, ?, ?, ?, ?)";
                        OdbcCommand cmd1 = new OdbcCommand(sql1, conn);
                        cmd1.Parameters.AddWithValue("?", txtStudentID.Text);
                        cmd1.Parameters.AddWithValue("?", txtFirstName.Text);
                        cmd1.Parameters.AddWithValue("?", txtLastName.Text);
                        cmd1.Parameters.AddWithValue("?", txtPhoneNumber.Text);
                        cmd1.Parameters.AddWithValue("?", txtEmail.Text);
                        cmd1.Parameters.AddWithValue("?", balanceValue);
                        cmd1.Parameters.AddWithValue("?", DateTime.Now.Date);
                        cmd1.ExecuteNonQuery();

                        // 4. INSERT INTO TBL_ENROLLMENT_STATUS (One-to-One Connection)
                        string sql2 = "INSERT INTO TBL_ENROLLMENT_STATUS (STUDENT_ID, YEAR_LEVEL, SEMESTER) VALUES (?, ?, ?)";
                        OdbcCommand cmd2 = new OdbcCommand(sql2, conn);
                        cmd2.Parameters.AddWithValue("?", txtStudentID.Text);
                        cmd2.Parameters.AddWithValue("?", "1st Year");
                        cmd2.Parameters.AddWithValue("?", "1st Semester");
                        cmd2.ExecuteNonQuery();

                        LoadData();

                        // 5. SUCCESS POP-UP
                        string successMsg = $"?? STUDENT ADDED SUCCESSFULLY!\n\nID: {txtStudentID.Text}\n" +
                                          $"Name: {txtFirstName.Text} {txtLastName.Text}\n" +
                                          $"Balance: ?{balanceValue}\nEnrollment Date: Today";
                        MessageBox.Show(successMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    conn.Open();
                    new OdbcCommand($"DELETE FROM TBL_ENROLLMENT_STATUS WHERE STUDENT_ID='{txtStudentID.Text}'", conn).ExecuteNonQuery();
                    new OdbcCommand($"DELETE FROM TBL_STUDENTS WHERE STUDENT_ID='{txtStudentID.Text}'", conn).ExecuteNonQuery();
                    LoadData();
                    ClearFields();
                    MessageBox.Show("??? Student fully deleted.");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                try
                {
                    conn.Open();
                    decimal b = 0; decimal.TryParse(txtBalance.Text, out b);
                    string sql = "UPDATE TBL_STUDENTS SET FIRST_NAME=?, LAST_NAME=?, PHONE=?, EMAIL=?, BALANCE=? WHERE STUDENT_ID=?";
                    OdbcCommand cmd = new OdbcCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("?", txtLastName.Text);
                    cmd.Parameters.AddWithValue("?", txtPhoneNumber.Text);
                    cmd.Parameters.AddWithValue("?", txtEmail.Text);
                    cmd.Parameters.AddWithValue("?", b);
                    cmd.Parameters.AddWithValue("?", txtStudentID.Text);
                    cmd.ExecuteNonQuery();
                    LoadData();
                    MessageBox.Show("? Record Updated!");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            using (OdbcConnection conn = new OdbcConnection(connString))
            {
                OdbcCommand cmd = new OdbcCommand("SELECT * FROM TBL_STUDENTS WHERE STUDENT_ID = ?", conn);
                cmd.Parameters.AddWithValue("?", txtStudentID.Text);
                conn.Open();
                OdbcDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtFirstName.Text = dr["FIRST_NAME"].ToString();
                    txtLastName.Text = dr["LAST_NAME"].ToString();
                    txtPhoneNumber.Text = dr["PHONE"].ToString();
                    txtEmail.Text = dr["EMAIL"].ToString();
                    txtBalance.Text = dr["BALANCE"].ToString();
                }
                else { MessageBox.Show("?? Student ID not found."); }
            }
        }

        // ==================== NAVIGATION & PRINT ====================

        private void btnNext_Click(object sender, EventArgs e) { if (pos < dtStudents.Rows.Count - 1) { pos++; ShowRow(pos); } }
        private void btnPervious_Click(object sender, EventArgs e) { if (pos > 0) { pos--; ShowRow(pos); } }
        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog ppd = new PrintPreviewDialog { Document = studentPrintDoc };
            ppd.ShowDialog();
        }

        private void studentPrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            // UPDATED PRINT LAYOUT
            string header = "==============================\n";
            string title = "        STUDENT RECORD        \n";
            string line = "==============================\n\n";

            string info = $"Student ID: {txtStudentID.Text}\n" +
                         $"Name:       {txtFirstName.Text} {txtLastName.Text}\n" +
                         $"Phone:      {txtPhoneNumber.Text}\n" +
                         $"Email:      {txtEmail.Text}\n" +
                         $"Enrollment: {txtEnrollmentDate.Text}\n" +
                         $"Balance:    ?{txtBalance.Text}\n";

            string fullPrint = header + title + line + info + "\n" + header;

            e.Graphics.DrawString(fullPrint, new System.Drawing.Font("Courier New", 12), System.Drawing.Brushes.Black, 100, 100);
        }

        private void ClearFields()
        {
            foreach (Control c in this.Controls) if (c is TextBox) ((TextBox)c).Clear();
            pos = 0;
        }

        private bool ValidateFields() => !string.IsNullOrWhiteSpace(txtStudentID.Text);
        private void lblPhoneNumber_Click(object sender, EventArgs e) { }
    }
}