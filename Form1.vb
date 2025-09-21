Imports Guna.UI2.AnimatorNS

Public Class Form1
    'Master Key
    Private Const MasterKeyPassword As String = "nomvc2025@casestudy"

    'Account Class
    Public Class Account
        Public Property Username As String
        Public Property Password As String

        Public Sub New(username As String, password As String)
            Me.Username = username
            Me.Password = password
        End Sub

        Public Function GetDetails() As List(Of String)
            Dim details As New List(Of String)
            details.Add(Username)
            details.Add(Password)
            Return details
        End Function
    End Class

    Private Shared isDataLoaded As Boolean = False


    'Default Constructor
    Public Sub New()

        InitializeComponent()

        If Not isDataLoaded Then
            PredefinedAccounts()
            isDataLoaded = True
        End If
    End Sub

    'Predefined Accounts
    Public Sub PredefinedAccounts()
        Dim account1 = New Account("nomvc", "vetclinic")

        AddAccount(account1)
    End Sub

    'For Control Container Movable Form
    Dim MousePosition As Point
    Dim isMove As Boolean = False

    'Login Button WHich verifies Username and password
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim LogAccount As Account
        Dim isLogin As Boolean = False
        Dim accounts As List(Of Account) = GetAllAccounts()

        If txtUsername.Text = "" Then
            MessageBox.Show("Please enter your username", "Username missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtPassword.Text = "" Then
            MessageBox.Show("Please enter your password", "Password Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        For Each acc As Account In accounts

            Dim username As String = acc.GetDetails(0)
            Dim password As String = acc.GetDetails(1)

            If txtUsername.Text = username AndAlso txtPassword.Text = password Then
                LogAccount = New Account(acc.Username, acc.Password)
                isLogin = True
                Exit For
            Else
                isLogin = False
            End If
        Next
        If isLogin = True Then
            Form2.Show()
            Me.Hide()
        Else
            MessageBox.Show("Please check your username or password", "Invalid Account", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub

    'Exit the System
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles picbxExit.Click
        Me.Close()
    End Sub

    'Cursor Exit Button
    Private Sub PictureBox1_MouseHover(sender As Object, e As EventArgs) Handles picbxExit.MouseHover
        Me.Cursor = Cursors.Hand
    End Sub

    'Cursor Exit Button
    Private Sub PictureBox1_MouseLeave(sender As Object, e As EventArgs) Handles picbxExit.MouseLeave
        Me.Cursor = Cursors.Default
    End Sub

    'For Movable Form
    Private Sub pnlControlContainer_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlControlContainer.MouseDown
        If e.Button = MouseButtons.Left Then
            MousePosition = e.Location
            Me.Cursor = Cursors.SizeAll
            isMove = True
        End If

    End Sub
    'For Movable Form
    Private Sub pnlControlContainer_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlControlContainer.MouseMove
        If isMove Then
            Me.Location = e.Location + (Me.Location - MousePosition)
        End If

    End Sub
    'For Movable Form
    Private Sub pnlControlContainer_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlControlContainer.MouseUp
        If e.Button = MouseButtons.Left Then
            isMove = False
            Me.Cursor = Cursors.Default
        End If

    End Sub

    'ChangePassword Panel
    Private Sub llChangePassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles llChangePassword.LinkClicked
        pnlChangePassword.Visible = True
        pnlLoginContainer.Visible = False
    End Sub

    'Return to Login Panel
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        pnlChangePassword.Visible = False
        pnlLoginContainer.Visible = True
    End Sub

    'Submit for change password
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim accounts As List(Of Account) = GetAllAccounts()
        For Each acc As Account In accounts
            If txtMasterKey.Text = MasterKeyPassword Then
                If txtNewPassOP.Text <> txtConfirmNewPassCP.Text Then
                    MessageBox.Show("New password and confirm password do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                acc.Password = txtNewPassOP.Text
                MessageBox.Show("Password changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtMasterKey.Clear()
                txtConfirmNewPassCP.Clear()
                txtNewPassOP.Clear()

                Exit Sub
            End If
        Next
        MessageBox.Show("Master Key Incorrect.", "Key Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Class
