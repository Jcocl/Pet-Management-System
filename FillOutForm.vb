Public Class FillOutForm

    'Control
    Dim MousePosition As Point
    Dim isMove As Boolean = False
    Private Sub pnlControl_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseDown
        If e.Button = MouseButtons.Left Then
            MousePosition = e.Location
            Me.Cursor = Cursors.SizeAll
            isMove = True
        End If

    End Sub

    Private Sub pnlControl_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseMove
        If isMove Then
            Me.Location = e.Location + (Me.Location - MousePosition)
        End If

    End Sub

    Private Sub pnlControl_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseUp
        If e.Button = MouseButtons.Left Then
            isMove = False
            Me.Cursor = Cursors.Default
        End If

    End Sub
    'End of Control

    Dim AddedPetOwner As Form2.PetOwner
    Dim AddedPetDetails As Form2.Pet

    Dim Name As String
    Dim Age As Integer
    Dim Gender As String
    Dim Address As String

    Dim PetName As String
    Dim PetAge As Integer
    Dim PetBirthday As Date
    Dim Weight As Double
    Dim Type As String
    Dim VaccineStatus As String
    Dim NextVisit As Date

    Dim Procedure As String
    Private selectedDate As Date

    ' Add a constructor to accept the selectedDate
    Public Sub New(selectedDate As Date)
        InitializeComponent()
        Me.selectedDate = selectedDate
    End Sub

    Private Sub FillOutForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlProcedure.Visible = False
        pnlPetDetails.Visible = False
        pnlPetOwnerDetais.Visible = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text = "" Or txtAge.Text = "" Or cbSex.SelectedItem Is Nothing Or txtAddress.Text = "" Then
            MsgBox("Please fill in all fields.", MessageBoxIcon.Warning, "Null Values")
        ElseIf Not IsNumeric(txtAge.Text) Then
            MsgBox("Invalid Age! Please input numeric value", MessageBoxIcon.Warning, "Input Error")
        Else
            Name = txtName.Text
            Age = CInt(txtAge.Text)
            Gender = cbSex.SelectedItem.ToString()
            Address = txtAddress.Text


            pnlProcedure.Visible = False
            pnlPetDetails.Visible = True
            pnlPetOwnerDetais.Visible = False
        End If
    End Sub

    'Data Validation
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPetSubmit.Click
        If txtPetName.Text = "" Or txtPetAge.Text = "" Or txtPetWeight.Text = "" Or cbPetType.SelectedItem Is Nothing Or cbVaccineStatus.SelectedItem Is Nothing Then
            MsgBox("Please fill in all fields.", MessageBoxIcon.Warning, "Null Values")
        ElseIf Not IsNumeric(txtPetAge.Text) Then
            MsgBox("Invalid Age! Please input numeric value", MessageBoxIcon.Warning, "Input Error")
        ElseIf Not IsNumeric(txtPetWeight.Text) Then
            MsgBox("Invalid Weight! Please input numeric value", MessageBoxIcon.Warning, "Input Error")
        Else
            PetName = txtPetName.Text
            PetAge = CInt(txtPetAge.Text)
            PetBirthday = dtpPetBirthday.Value.Date
            Weight = CDbl(txtPetWeight.Text)
            Type = cbPetType.SelectedItem.ToString()
            VaccineStatus = cbVaccineStatus.SelectedItem.ToString()
            NextVisit = Nothing



            pnlProcedure.Visible = True
            pnlPetDetails.Visible = False
            pnlPetOwnerDetais.Visible = False

            txtTypeRO.Text = Type

        End If
    End Sub

    'Data Validation And Initialize New Customer Infomation
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If cbProcedure.SelectedItem Is Nothing Then
            MsgBox("Please fill in all fields.", MessageBoxIcon.Warning, "Null Values")
        Else
            Procedure = cbProcedure.SelectedItem.ToString()
            Dim confirmationMessage As String = String.Format("Please confirm the information below: " & vbNewLine & "<====== PET OWNER ======>" & vbNewLine &
                                          "Name: {0}" & vbNewLine &
                                          "Age: {1}" & vbNewLine &
                                          "Gender: {2}" & vbNewLine &
                                          "Address: {3}" & vbNewLine &
                                          vbNewLine & "<========= PET =========>" & vbNewLine &
                                          "Pet Name: {4}" & vbNewLine &
                                          "Pet Age: {5}" & vbNewLine &
                                          "Pet BirthDay: {6}" & vbNewLine &
                                          "Pet Weight: {7}" & vbNewLine &
                                          "Pet Type: {8}" & vbNewLine &
                                          "Vaccine Status: {9}" & vbNewLine &
                                          "<========= PROCEDURE =========>" & vbNewLine &
                                          "Procedure: {10}" & vbNewLine &
                                          "Total Cost: {11}" & vbNewLine &
                                          vbNewLine & "Are you sure you want to proceed?", Name, Age, Gender, Address, PetName,
                                          PetAge, PetBirthday.ToString("MM/dd/yyyy"), Weight, Type, VaccineStatus, Procedure, CalculateCost(Type, Procedure))

            Dim dlgResult As DialogResult = MessageBox.Show(confirmationMessage, "Confirm Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                Dim TotalCost As Double = CalculateCost(Type, Procedure)
                AddBookedDate(selectedDate)
                AddedPetOwner = New Form2.PetOwner(Name, Age, Gender, Address)
                AddedPetDetails = New Form2.Pet(PetName, PetAge, PetBirthday, Weight, Type, VaccineStatus, NextVisit, Procedure, selectedDate, TotalCost)
                AddedPetOwner.Pets.Add(AddedPetDetails)

                Dim petOwnerData As New Form2.PetOwnerData(GetCustomerID, AddedPetOwner, AddedPetDetails)
                AddedPetDetails.PetID = petOwnerData.Id
                Database.AddPetOwnerData(petOwnerData)
                Form2.Show()
                Form2.UpdateBooking()
                Me.Hide()
                MessageBox.Show("Pet Owner and Pet details have been successfully added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Else
                MessageBox.Show("Operation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    'Given Calculate Cost
    Public Function CalculateCost(type As String, procedure As String)
        If type = "Feline" And procedure = "Check-Up" Then
            Return 500
        ElseIf type = "Canine" And procedure = "Check-Up" Then
            Return 400
        ElseIf type = "Reptile" And procedure = "Check-Up" Then
            Return 600
        ElseIf type = "Feline" And procedure = "Vaccine" Then
            Return 1000
        ElseIf type = "Canine" And procedure = "Vaccine" Then
            Return 1500
        ElseIf type = "Reptile" And procedure = "Vaccine" Then
            Return 2000
        Else
            Return 0
        End If
    End Function

    'If Procedure checkbox is changed then the total cost is also updated
    Private Sub cbProcedure_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbProcedure.SelectedIndexChanged
        If cbProcedure.SelectedIndex <> -1 Then
            Dim selectedItem As String = cbProcedure.SelectedItem.ToString()
            Dim TotalCost As Double = CalculateCost(Type, selectedItem)

            txtTotalCostRO.Text = TotalCost.ToString("C2")
        End If
    End Sub

    'Return to previous form
    Private Sub btnForm3Return_Click(sender As Object, e As EventArgs) Handles btnForm3Return.Click
        pnlPetOwnerDetais.Visible = False
        pnlProcedure.Visible = False
        pnlPetDetails.Visible = True
    End Sub

    'Return to previous form
    Private Sub btnForm2Return_Click(sender As Object, e As EventArgs) Handles btnForm2Return.Click
        pnlPetOwnerDetais.Visible = True
        pnlProcedure.Visible = False
        pnlPetDetails.Visible = False
    End Sub

    'Return to Form 2
    Private Sub picbxExit_Click(sender As Object, e As EventArgs) Handles picbxExit.Click
        Me.Close()
        Form2.Show()
    End Sub
End Class