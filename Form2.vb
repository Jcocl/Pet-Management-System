Imports FontAwesome.Sharp
Imports NOMVC.Form2
Imports System.Drawing.Text
Imports System.Net
Imports System.Security.Cryptography.X509Certificates
Imports System.Windows.Media.Media3D

Public Class Form2
    ' ╔══════════════════════════════╗
    ' ║       Section: 1             ║
    ' ╚══════════════════════════════╝
    '<=========================================================== Move Form and Exit Form ============================================================>

    'Declaration of Variable
    '- to store the position of mouse (point), and a boolean variable to check if form should move
    Dim MousePosition As Point
    Dim isMove As Boolean = False

    'Initialization
    '- of mouse current position if left mouse is click
    '- if left mouse is click then isMove will be true
    Private Sub pnlControl_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseDown
        If e.Button = MouseButtons.Left Then
            MousePosition = e.Location
            Me.Cursor = Cursors.SizeAll
            isMove = True
        End If
    End Sub

    'Manipulation
    '- if mouse is move then the location of form should follow mouse cursor
    Private Sub pnlControl_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseMove
        If isMove Then
            Me.Location = e.Location + (Me.Location - MousePosition)
        End If

    End Sub

    'Termination
    ' - if mouse is up (unclick) or not pressed down then manipulation stops (is move goes to false)
    Private Sub pnlControl_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlControl.MouseUp
        If e.Button = MouseButtons.Left Then
            isMove = False
            Me.Cursor = Cursors.Default
        End If
    End Sub

    'Control Button
    ' - only exits the current form (form2), and goes back to form1 (similar to logging out)
    Private Sub picbxExit_Click(sender As Object, e As EventArgs) Handles picbxExit.Click
        Me.Hide()
        Form1.Show()
    End Sub
    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of Move Form & Exit Form=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 2             ║
    ' ╚══════════════════════════════╝
    '<=========================================================== Form 2 Constructor ============================================================>

    'Static Variable
    '- (Static or Shared) a variable that its value will not be deleted while the program is running.
    '- only confirms if form have previously loaded
    Private Shared isDataLoaded As Boolean = False

    'Initializing Methods
    '- when current form is called (Form2 Class) this will executed
    '- Loads predefined values and display it
    Public Sub New()
        InitializeComponent()

        If Not isDataLoaded Then
            LoadPredefinedData()
            UpdatePetsSalesAndOwnerCounter()
            isDataLoaded = True
        End If
        Me.DoubleBuffered = True
    End Sub

    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of Form 2 Constructor =/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 3             ║
    ' ╚══════════════════════════════╝
    '<=========================================================== PreDefinedData ============================================================>

    'Predefined Customers
    '- gives pre initialize customers, pets and other details for demonstration purposes
    Private Sub LoadPredefinedData()
        ' Helper function for consistent date parsing
        Dim ParseDate As Func(Of String, Date) = Function(dateStr As String) _
        Date.ParseExact(dateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture)

        'First Client
        Dim AddedPetOwner As New PetOwner("Reynante Capulong", 29, "Male", "San Miguel, Tarlac City")
        Dim PetBirthday As Date = ParseDate("03/15/2025")
        Dim selectedDate As Date = ParseDate("04/16/2025")
        Dim nextVisit As Date = ParseDate("05/30/2025")
        Dim AddedPetDetails As New Pet("Browny", 2, PetBirthday, 12, "Canine", "Complete", nextVisit, "Vaccine", selectedDate)
        AddedPetDetails.PetPaymentStatus = True
        AddedPetDetails.PetBill = CalculateCost(AddedPetDetails.Type, AddedPetDetails.Procedure)
        Dim petOwnerData As New PetOwnerData(101, AddedPetOwner, AddedPetDetails)
        AddedPetDetails.PetID = petOwnerData.Id
        AddedPetOwner.Pets.Add(AddedPetDetails)
        Database.AddPetOwnerData(petOwnerData)

        '2nd pet of First Client
        Dim PetBirthday_2 As Date = ParseDate("05/02/2024")
        Dim selectedDate_2 As Date = ParseDate("05/13/2025")
        Dim AddedPetDetails_2 As New Pet("Giant", 12, PetBirthday_2, 30, "Canine", "Complete", Nothing, "Check-Up", selectedDate_2)
        AddedPetDetails_2.PetBill = CalculateCost(AddedPetDetails_2.Type, AddedPetDetails_2.Procedure)
        Dim petOwnerData_2 As New PetOwnerData(101, AddedPetOwner, AddedPetDetails_2)
        AddedPetDetails_2.PetID = petOwnerData_2.Id
        AddedPetOwner.Pets.Add(AddedPetDetails_2)

        '3rd pet of First Client
        Dim PetBirthday_3 As Date = ParseDate("11/01/2024")
        Dim selectedDate_3 As Date = ParseDate("05/12/2025")
        Dim AddedPetDetails_3 As New Pet("Rufa", 6, PetBirthday_3, 30, "Canine", "Incomplete", Nothing, "Check-Up", selectedDate_3)
        AddedPetDetails_3.PetBill = CalculateCost(AddedPetDetails_3.Type, AddedPetDetails_3.Procedure)
        Dim petOwnerData_3 As New PetOwnerData(101, AddedPetOwner, AddedPetDetails_3)
        AddedPetDetails_3.PetID = petOwnerData_3.Id
        AddedPetOwner.Pets.Add(AddedPetDetails_3)

        ' Second Client
        Dim AddedPetOwner1 As New PetOwner("Jazzmine Faye Samson", 99, "Female", "San Rafael, Tarlac City")
        Dim PetBirthday1 As Date = ParseDate("01/20/2024")
        Dim selectedDate1 As Date = ParseDate("05/14/2025")
        Dim AddedPetDetails1 As New Pet("Curry", 16, PetBirthday1, 20, "Canine", "Complete", Nothing, "Check-Up", selectedDate1)
        AddedPetDetails1.PetPaymentStatus = True
        Dim petOwnerData1 As New PetOwnerData(102, AddedPetOwner1, AddedPetDetails1)
        AddedPetDetails1.PetBill = CalculateCost(AddedPetDetails1.Type, AddedPetDetails1.Procedure)
        AddedPetDetails1.PetID = petOwnerData1.Id
        AddedPetOwner1.Pets.Add(AddedPetDetails1)
        Database.AddPetOwnerData(petOwnerData1)

        '2nd pet of Second Client
        Dim PetBirthday1_2 As Date = ParseDate("05/20/2024")
        Dim selectedDate1_2 As Date = ParseDate("05/17/2025")
        Dim AddedPetDetails1_2 As New Pet("Pinky", 12, PetBirthday1_2, 20, "Feline", "Complete", Nothing, "Check-Up", selectedDate1_2)
        AddedPetDetails1_2.PetPaymentStatus = True
        Dim petOwnerData1_2 As New PetOwnerData(102, AddedPetOwner1, AddedPetDetails1_2)
        AddedPetDetails1_2.PetBill = CalculateCost(AddedPetDetails1_2.Type, AddedPetDetails1_2.Procedure)
        AddedPetDetails1_2.PetID = petOwnerData1_2.Id
        AddedPetOwner1.Pets.Add(AddedPetDetails1_2)

        ' Third Client
        Dim AddedPetOwner2 As New PetOwner("Jimboy Fernandez", 19, "Male", "San Miguel, Tarlac City")
        Dim PetBirthday2 As Date = ParseDate("02/09/2024")
        Dim selectedDate2 As Date = ParseDate("05/19/2025")
        Dim AddedPetDetails2 As New Pet("Chelsea", 15, PetBirthday2, 20, "Feline", "Incomplete", Nothing, "Vaccine", selectedDate2)
        Dim petOwnerData2 As New PetOwnerData(103, AddedPetOwner2, AddedPetDetails2)
        AddedPetDetails2.PetBill = CalculateCost(AddedPetDetails2.Type, AddedPetDetails2.Procedure)
        AddedPetDetails2.PetID = petOwnerData2.Id
        AddedPetOwner2.Pets.Add(AddedPetDetails2)
        Database.AddPetOwnerData(petOwnerData2)

        'Fourth Client
        Dim AddedPetOwner3 As New PetOwner("John Lorenz Ordona", 38, "Male", "Conception, Tarlac")
        Dim PetBirthday3 As Date = ParseDate("06/09/2020")
        Dim selectedDate3 As Date = ParseDate("05/23/2025")
        Dim AddedPetDetails3 As New Pet("Lolong", 59, PetBirthday3, 34, "Reptile", "Incomplete", Nothing, "Check-Up", selectedDate3)
        Dim petOwnerData3 As New PetOwnerData(104, AddedPetOwner3, AddedPetDetails3)
        AddedPetDetails3.PetBill = CalculateCost(AddedPetDetails3.Type, AddedPetDetails3.Procedure)
        AddedPetDetails3.PetID = petOwnerData3.Id
        AddedPetOwner3.Pets.Add(AddedPetDetails3)
        Database.AddPetOwnerData(petOwnerData3)

        'Fifth Client
        Dim AddedPetOwner4 As New PetOwner("Sean Tolentino", 71, "Male", "Burot, Tarlac City")
        Dim PetBirthday4 As Date = ParseDate("06/09/2022")
        Dim selectedDate4 As Date = ParseDate("05/29/2025")
        Dim AddedPetDetails4 As New Pet("Daniel", 35, PetBirthday4, 15, "Feline", "Incomplete", Nothing, "Vaccine", selectedDate4)
        Dim petOwnerData4 As New PetOwnerData(105, AddedPetOwner4, AddedPetDetails4)
        AddedPetDetails4.PetBill = CalculateCost(AddedPetDetails4.Type, AddedPetDetails4.Procedure)
        AddedPetDetails4.PetID = petOwnerData4.Id
        AddedPetOwner4.Pets.Add(AddedPetDetails4)
        Database.AddPetOwnerData(petOwnerData4)
    End Sub
    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of PreDefined Data=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 4             ║
    ' ╚══════════════════════════════╝
    '<===========================================================FORM 2 LOAD============================================================>

    'Pre-Execution
    '- auto execution if the form (form2) is loaded
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        btnDashboard.PerformClick()
        UpdatePetsSalesAndOwnerCounter()

    End Sub
    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of FORM 2 LOAD=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 5             ║
    ' ╚══════════════════════════════╝
    '<===========================================================SUB-PROCEDURE============================================================>

    'Buttons Animation Sub Procedure
    '- transform the color of each button when pressed that will create visual effects
    Private Sub HighlightButton(selectedButton As Button)
        Dim defaultColor As Color = Color.FromArgb(73, 92, 106)
        Dim defaultIconColor As Color = Color.WhiteSmoke
        Dim defaultCharColor As Color = Color.FromArgb(227, 227, 227)

        Dim buttons() As IconButton = {btnDashboard, btnPetOwners, btnPets, btnAppointments, btnBilling, btnLogout}
        For Each btn As IconButton In buttons
            btn.BackColor = defaultColor
            btn.ForeColor = defaultCharColor
            btn.IconColor = defaultIconColor
            btn.Padding = New Padding(0, 8, 0, 0)
            btn.IconSize = 50
        Next
    End Sub

    'Panels visibility manipulation
    '- sub procedure that will help us reduce code for panels visibility control
    Private Sub ShowPanel(panel As Panel)
        Dim panels() As Panel = {pnlDashboard, pnlPets, pnlPetOwners, pnlAppointments, pnlBilling}
        For Each pnl As Panel In panels
            pnl.Visible = False
        Next
        panel.Visible = True
    End Sub

    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of SUB-PROCEDURE=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 6             ║
    ' ╚══════════════════════════════╝
    '<===========================================================BUTTONS============================================================>
    'SideBar DashBoard Button
    '- Initialize the backcolor, iconcolor, and forecolor creating visual effects
    '- When clicked all panels is disabled except dashboard panel
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        HighlightButton(btnDashboard)
        btnDashboard.BackColor = Color.FromArgb(245, 245, 245)
        ShowPanel(pnlDashboard)
        btnDashboard.IconColor = Color.FromArgb(43, 43, 43)
        btnDashboard.ForeColor = Color.FromArgb(50, 50, 50)
        btnDashboard.Padding = New Padding(10, 8, 0, 0)
        btnDashboard.IconSize = 65


        '- displays descriptive statistics
        UpdatePetsSalesAndOwnerCounter()

        '- this is intended for the Pet panel so whenever owners is selected and tries switching to another panel, pet owners checklist will deselected.
        ExitPetPanel()
    End Sub

    'SideBar Pets Button
    'Just read the Dashboard button description it is similar to that
    Private Sub btnPets_Click(sender As Object, e As EventArgs) Handles btnPets.Click
        HighlightButton(btnPets)
        btnPets.BackColor = Color.FromArgb(245, 245, 245)
        ShowPanel(pnlPets)
        btnPets.IconColor = Color.FromArgb(43, 43, 43)
        btnPets.ForeColor = Color.FromArgb(50, 50, 50)
        btnPets.Padding = New Padding(10, 8, 0, 0)
        btnPets.IconSize = 65

        ShowPets()

    End Sub

    'SideBar PetOwners Button
    'Just read the Dashboard button description it is similar to that
    Private Sub btnPetOwners_Click(sender As Object, e As EventArgs) Handles btnPetOwners.Click
        HighlightButton(btnPetOwners)
        btnPetOwners.BackColor = Color.FromArgb(245, 245, 245)
        ShowPanel(pnlPetOwners)
        LoadPetOwnersToGrid()
        btnPetOwners.IconColor = Color.FromArgb(43, 43, 43)
        btnPetOwners.ForeColor = Color.FromArgb(50, 50, 50)
        btnPetOwners.Padding = New Padding(10, 8, 0, 0)
        btnPetOwners.IconSize = 65
        ExitPetPanel()
    End Sub

    'SideBar Appointments Button
    'Just read the Dashboard button description it is similar to that
    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        HighlightButton(btnAppointments)
        btnAppointments.BackColor = Color.FromArgb(245, 245, 245)
        ShowPanel(pnlAppointments)
        btnAppointments.IconColor = Color.FromArgb(43, 43, 43)
        btnAppointments.ForeColor = Color.FromArgb(50, 50, 50)
        btnAppointments.Padding = New Padding(10, 8, 0, 0)
        btnAppointments.IconSize = 65
        UpdateBooking()
        UpdateBooking()
        ExitPetPanel()
    End Sub

    'SideBar Billing Button
    'Just read the Dashboard button description it is similar to that
    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        HighlightButton(btnBilling)
        btnBilling.BackColor = Color.FromArgb(245, 245, 245)
        ShowPanel(pnlBilling)
        btnBilling.IconColor = Color.FromArgb(43, 43, 43)
        btnBilling.ForeColor = Color.FromArgb(50, 50, 50)
        btnBilling.Padding = New Padding(10, 8, 0, 0)
        btnBilling.IconSize = 65
        LoadBillingGrid()
        ExitPetPanel()
    End Sub

    'SideBar System Button
    'Just read the Dashboard button description it is similar to that
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim dlgResult As DialogResult
        dlgResult = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If dlgResult = DialogResult.Yes Then
            Dim loginForm As New Form1()
            loginForm.Show()
            Me.Close()
        End If
    End Sub
    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of BUTTONS=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 7             ║
    ' ╚══════════════════════════════╝
    '<===========================================================CLASSES============================================================>


    'PetOwnerAllData Class
    Public Class PetOwnerData
        'Properties of PetOwnerData Class
        Public Property Id As Integer
        Public Property petOwner As PetOwner
        Public Property pet As Pet

        'Constructor
        Public Sub New(tempID As Integer, tempPetOwner As PetOwner, tempPet As Pet)
            Id = tempID
            petOwner = tempPetOwner
            pet = tempPet

        End Sub

        'Methods (Functions and Sub-Procedures)
        Public Function GetPetOwnerDetails() As List(Of String)
            Dim ownerDetails As New List(Of String)
            ownerDetails.Add(Id)
            ownerDetails.Add(petOwner.Name)
            ownerDetails.Add(petOwner.Age.ToString())
            ownerDetails.Add(petOwner.Sex)
            ownerDetails.Add(petOwner.Address)
            Dim petDetails As New List(Of String)
            Return ownerDetails
        End Function
        Public Function GetPetDetails() As List(Of String)
            Dim details As New List(Of String)
            details.Add(pet.PetName)
            details.Add(pet.Age.ToString())
            If pet.Birthday <> Nothing Then
                details.Add(pet.Birthday.ToString("MM-dd-yyyy"))
            Else
                details.Add("N/A")
            End If
            details.Add(pet.Weight.ToString())
            details.Add(pet.Type)
            details.Add(pet.VaccinateStatus)

            If pet.NextVisit <> Nothing Then
                details.Add(pet.NextVisit.ToString("MM-dd-yyyy"))
            Else
                details.Add("N/A")
            End If

            details.Add(pet.PetID.ToString())
            details.Add(pet.Procedure.ToString)
            details.Add(pet.Appointment.ToString("MM/dd/yyyy"))
            Return details
        End Function
    End Class

    'PetOwner Class
    Public Class PetOwner
        'Properties
        Public Property Name As String
        Public Property Age As Integer
        Public Property Sex As String
        Public Property Address As String
        Public Property Pets As List(Of Pet)

        'Constructor
        Public Sub New(name As String, age As Integer, sex As String, address As String)
            Me.Name = name
            Me.Age = age
            Me.Sex = sex
            Me.Address = address
            Me.Pets = New List(Of Pet)
        End Sub

        'Methods
        Public Function GetPetOwnerDetails() As (List(Of String), List(Of String))
            Dim ownerDetails As New List(Of String)
            ownerDetails.Add(Name)
            ownerDetails.Add(Age.ToString())
            ownerDetails.Add(Sex)
            ownerDetails.Add(Address)

            Dim petDetails As New List(Of String)

            If Pets Is Nothing OrElse Pets.Count = 0 Then
                petDetails.Add("No pets available.")
            Else
                For Each pet As Pet In Pets
                    petDetails.AddRange(pet.GetPetDetails())
                Next
            End If

            Return (ownerDetails, petDetails)
        End Function

    End Class

    'Pet Class
    Public Class Pet
        'Properties
        Public Property PetID As Integer
        Public Property PetName As String
        Public Property Age As Integer
        Public Property Birthday As Date
        Public Property Weight As Double
        Public Property Type As String
        Public Property VaccinateStatus As String
        Public Property NextVisit As Date
        Public Property Procedure As String
        Public Property Appointment As Date
        Public Property PetBill As Double
        Public Property PetPaymentStatus As Boolean = False

        'Constructor
        Public Sub New(petName As String, age As Integer, birthday As Date, weight As Double, type As String, vaccinatedStatus As String, nextVisit As Date)
            Me.PetName = petName
            Me.Age = age
            Me.Birthday = birthday
            Me.Weight = weight
            Me.Type = type
            Me.VaccinateStatus = vaccinatedStatus
            Me.NextVisit = nextVisit
        End Sub
        Public Sub New(petName As String, age As Integer, birthday As Date, weight As Double, type As String, vaccinatedStatus As String, nextVisit As Date, procedure As String, appointment As Date)
            Me.PetName = petName
            Me.Age = age
            Me.Birthday = birthday
            Me.Weight = weight
            Me.Type = type
            Me.VaccinateStatus = vaccinatedStatus
            Me.NextVisit = nextVisit
            Me.Procedure = procedure
            Me.Appointment = appointment
            AddBookedDate(appointment)
            AddBookedDate(nextVisit)
        End Sub
        Public Sub New(petName As String, age As Integer, birthday As Date, weight As Double, type As String, vaccinatedStatus As String, nextVisit As Date, procedure As String, appointment As Date, petBill As Double)
            Me.PetName = petName
            Me.Age = age
            Me.Birthday = birthday
            Me.Weight = weight
            Me.Type = type
            Me.VaccinateStatus = vaccinatedStatus
            Me.NextVisit = nextVisit
            Me.Procedure = procedure
            Me.Appointment = appointment
            Me.PetBill = petBill
            AddBookedDate(appointment)
            AddBookedDate(nextVisit)
        End Sub

        'Methods
        Public Function GetPetDetails() As List(Of String)
            Dim details As New List(Of String)
            details.Add(PetName)
            details.Add(Age.ToString())
            details.Add(Birthday.ToString("MM-dd-yyyy"))
            details.Add(Weight.ToString())
            details.Add(Type)
            details.Add(VaccinateStatus)
            If NextVisit <> Nothing Then
                details.Add(NextVisit.ToString("MM-dd-yyyy"))
            Else
                details.Add("N/A")
            End If
            details.Add(PetID.ToString())
            details.Add(Procedure)
            details.Add(Appointment.ToString("MM/dd/yyyy"))
            details.Add(PetBill.ToString("C2"))
            Return details
        End Function

        Public Sub SetID(petID As Integer)
            Me.PetID = petID
        End Sub
    End Class

    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of Classes=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 8             ║
    ' ╚══════════════════════════════╝
    '<===========================================================Dashboard PANEL============================================================>

    'Dashboard Update
    '- a sub procedure that gives realtime update to the Dashboard panel descriptive panels
    Public Sub UpdatePetsSalesAndOwnerCounter()
        'Initialize
        Dim NumberOfSales As Double = 0
        Dim NumberOfOwners As Integer = 0
        Dim NumberOfPets As Integer = 0
        Dim NumberOfPending As Integer = 0
        Dim nearestAppointment As DateTime = DateTime.MaxValue
        Dim NumberOfVaccine As Integer = 0
        Dim NumberOfCheckUp As Integer = 0
        Dim petOwners As List(Of PetOwnerData) = GetAllPetOwnerData()

        'Iterates each Petownerdata and pets using outer and inner loop
        For Each owner As PetOwnerData In petOwners
            NumberOfOwners += 1
            For Each pet As Pet In owner.petOwner.Pets
                NumberOfPets += 1
                If pet.Procedure = "Vaccine" Then
                    NumberOfVaccine += 1
                End If
                If pet.Procedure = "Check-Up" Then
                    NumberOfCheckUp += 1
                End If
                If pet.Appointment.Date > DateTime.Now AndAlso pet.Appointment.Date < nearestAppointment Then
                    nearestAppointment = pet.Appointment.Date
                End If

                If pet.PetPaymentStatus = True Then
                    NumberOfSales += pet.PetBill
                End If
                If pet.PetPaymentStatus = False Then
                    NumberOfPending += pet.PetBill
                End If
            Next
        Next


        'Clears textbox data fields so it can be used again
        txtNoOfSales.Text = NumberOfSales.ToString("C2")
        txtNoOfPets.Text = NumberOfPets.ToString()
        txtNoOfCustomer.Text = NumberOfOwners.ToString()
        txtPendingPayment.Text = "-" & NumberOfPending.ToString("C2")
        txtAppointments.Text = nearestAppointment.ToString("MM/dd/yyyy")
        txtVaccine.Text = NumberOfVaccine.ToString()
        txtCheckUp.Text = NumberOfCheckUp.ToString()

    End Sub

    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=END of Dashboard PANEL=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 9             ║
    ' ╚══════════════════════════════╝
    '<===========================================================PetOwners PANEL============================================================>
    'Clear Button
    '- obviously clears each textbox and other input controls
    Private Sub btnOwnerClear_Click(sender As Object, e As EventArgs)
        txtName.Clear()
        txtAge.Clear()
        txtAddress.Clear()
        cbSex.SelectedItem = Nothing
    End Sub

    'Loads Data to DataGridView
    ' - displays all the PetOwners in datagridview control to columns and rows
    Private Sub LoadPetOwnersToGrid()
        dgvPetOwners.Rows.Clear()
        Dim PetOwnersData As List(Of PetOwnerData) = GetAllPetOwnerData()

        'Iteration of Each PetOwnersData (OuterLoop)
        For Each owner As PetOwnerData In PetOwnersData
            Dim ownerDetails = owner.GetPetOwnerDetails()
            Dim petNames As New List(Of String)

            'Iteration of Each Pets (InnerLoop)
            For Each pet As Pet In owner.petOwner.Pets
                petNames.Add(pet.PetName)
            Next
            Dim petNamesString As String = String.Join(", ", petNames)

            dgvPetOwners.Rows.Add(ownerDetails(0), ownerDetails(1), ownerDetails(2), ownerDetails(3), ownerDetails(4), petNamesString)
        Next
        FixForDgvAutoFontStyle()
    End Sub

    'Displays Data
    '- when selecting a row the data each cells will display to the textbox and other controls
    Private Sub dgvPetOwners_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPetOwners.SelectionChanged
        'Initializaation
        Dim selectedRow As DataGridViewRow = dgvPetOwners.CurrentRow
        Dim selectedID As Integer = CInt(selectedRow.Cells(0).Value)
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()

        'Iteration of PetOwnerList
        For Each owner As PetOwnerData In petOwnerList
            If owner.Id = selectedID Then
                txtName.Text = owner.petOwner.Name
                txtAge.Text = owner.petOwner.Age.ToString()
                cbSex.SelectedItem = owner.petOwner.Sex
                txtAddress.Text = owner.petOwner.Address
                Exit For
            End If
        Next

    End Sub

    'Update or Modify
    '- updates the data based on textbox and control values
    Private Sub btnOwnerUpdate_Click(sender As Object, e As EventArgs) Handles btnOwnerUpdate.Click
        Dim selectedRow As DataGridViewRow = dgvPetOwners.CurrentRow
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        Dim selectedID As Integer = CInt(selectedRow.Cells(0).Value)

        'Data Validation
        If Not PetOwnerInputChecker() Then
            Exit Sub
        End If

        'Iteration of PetOwnerList
        For Each owner As PetOwnerData In petOwnerList
            If owner.Id = selectedID Then
                owner.petOwner.Name = txtName.Text
                owner.petOwner.Age = CInt(txtAge.Text)
                owner.petOwner.Sex = cbSex.SelectedItem.ToString()
                owner.petOwner.Address = txtAddress.Text
                Exit For
            End If
        Next

        LoadPetOwnersToGrid()

        MessageBox.Show("Pet Owner added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    'Delete Button
    '- deleting the PetOwner in the list using if-else and loop statements
    Private Sub btnOwnerDelete_Click(sender As Object, e As EventArgs) Handles btnOwnerDelete.Click
        'Initialization
        Dim selectedRow As DataGridViewRow = dgvPetOwners.CurrentRow
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        Dim selectedID As Integer = CInt(selectedRow.Cells(0).Value)
        Dim result As DialogResult

        'Checks if Owners is = 1 and not allow deletion if it's true
        If dgvPetOwners.Rows.Count = 1 Then
            MessageBox.Show("Deletion not allowed. There must be at least one owner.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        result = MessageBox.Show("Are you sure you want to delete this owner?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        'Delete operation
        If result = DialogResult.Yes Then
            For Each owner As PetOwnerData In petOwnerList
                If owner.Id = selectedID Then

                    For Each pet As Pet In owner.petOwner.Pets
                        ListOfBookedDates.Remove(pet.Appointment)
                        ListOfBookedDates.Remove(pet.NextVisit)
                    Next
                    Database.GetAllPetOwnerData().Remove(owner)
                    Exit For
                End If
            Next
            LoadPetOwnersToGrid()
        End If



    End Sub

    'Data Validation Function
    Private Function PetOwnerInputChecker()
        'Checks null fields
        If txtName.Text = "" Or txtAge.Text = "" Or cbSex.SelectedItem = Nothing Or txtAddress.Text = "" Then
            MessageBox.Show("Please input all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        'Checks numeric textbox
        If Not IsNumeric(txtAge.Text) Then
            MessageBox.Show("Please input a numeric value for age.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True

    End Function

    'Force Format
    '- forcely initialize fontstyle of Pet Owners due to its unpredicted changing of style.
    Private Sub FixForDgvAutoFontStyle()
        dgvPetOwners.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 10, FontStyle.Regular)
        dgvPetOwners.DefaultCellStyle.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        dgvPetOwners.ColumnHeadersHeight = 42

    End Sub




    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=PetOwners PANEL=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 10            ║
    ' ╚══════════════════════════════╝
    '<===========================================================Pet PANEL============================================================>
    'Challenging Part BOSS LEVEL

    'Adding Pets
    Private Sub btnPetCreate_Click(sender As Object, e As EventArgs) Handles btnPetCreate.Click
        'Initialize Pets
        Dim DateVisit As Date
        Dim selectedOwnerName As String = clbPetOwners.CheckedItems(0).ToString()
        Dim allOwners = GetAllPetOwnerData()
        Dim bookedDate As List(Of Date) = GetAllBookedDates()

        'Data Validation
        If clbPetOwners.CheckedItems.Count = 0 Then
            MessageBox.Show("Please select an owner to modify.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If clbPetOwners.CheckedItems.Count > 1 Then
            MessageBox.Show("When adding please select only one owner.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not InputChecker() Then
            Exit Sub
        End If
        If dtpAppointment.Checked = False Then
            MessageBox.Show("Please choose a date for the appointment.", "Appointment Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If dtpAppointment.Value.Date < DateTime.Today Then
            MessageBox.Show("Invalid Appointment! Please input a valid date.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If dtpNextVisit.Checked = True Then
            DateVisit = dtpNextVisit.Value.Date
            AddBookedDate(DateVisit)
        Else
            DateVisit = Nothing
        End If
        If dtpAppointment.Checked = True Then
            For Each d As Date In bookedDate
                If dtpAppointment.Value.Date = d Then
                    MessageBox.Show("This date is already booked. Please select another date.", "Date Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Next
        End If
        If dtpAppointment.Value.DayOfWeek = DayOfWeek.Sunday Then
            MessageBox.Show("Appointments cannot be scheduled on Sundays.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If cbProcedure.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a procedure.", "Null Values", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If



        'Iterates each owners
        For Each owner As PetOwnerData In allOwners
            Dim ownerDetails = owner.GetPetOwnerDetails()
            'Checks owner name
            If ownerDetails(1) = selectedOwnerName Then
                'Checks if pet name, and birthday is duplicate
                Dim duplicate = owner.petOwner.Pets.Any(Function(p) p.PetName.ToLower() = txtPetName.Text.Trim().ToLower() AndAlso p.Birthday = dtpPetBirthDay.Value.Date)
                If duplicate Then
                    MessageBox.Show("This pet already exists for the selected owner.", "Duplicate Pet", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                'Add the date in bookedDatelist
                AddBookedDate(dtpAppointment.Value.Date)
                'Create pet object
                Dim pet As New Pet(txtPetName.Text, CInt(txtPetAge.Text), dtpPetBirthDay.Value.Date, CDbl(txtPetWeight.Text), cbPetType.SelectedItem.ToString(), cbPetVaccine.SelectedItem.ToString(), DateVisit, cbProcedure.SelectedItem.ToString, dtpAppointment.Value.Date)
                pet.PetID = owner.Id
                pet.PetBill = CalculateCost(pet.Type, pet.Procedure)
                owner.petOwner.Pets.Add(pet)

                Exit For
            End If
        Next

        MessageBox.Show("Pet added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadPetToGrid()

        ClearPetFields()
    End Sub

    'Return Button
    '- returns to selecting checklist of owners
    Private Sub btnBackPanel_Click(sender As Object, e As EventArgs) Handles btnBackPanel.Click
        pnlSelectPetOwners.Visible = True
        dgvPetDetails.Rows.Clear()
    End Sub

    'DataGridView Seleciton
    '- when selection a row each colums will be displayed in the controls (e.g textbox, datetimepicker, combox, etc)
    Private Sub dgvPetDetails_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPetDetails.SelectionChanged
        ClearPetFields()

        'Initialization
        Dim selectedRow As DataGridViewRow = dgvPetDetails.CurrentRow
        Dim selectedID As Integer = CInt(selectedRow.Cells(10).Value)
        Dim selectedName As String = selectedRow.Cells(0).Value
        Dim selectedAge As Integer = CInt(selectedRow.Cells(1).Value)
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()

        'Iterates each of PetOwnerList
        For Each ownerData As PetOwnerData In petOwnerList
            If ownerData.Id = selectedID Then
                Dim pets As List(Of Pet) = ownerData.petOwner.Pets

                For Each pet As Pet In pets
                    If pet.PetName = selectedName Then
                        txtPetName.Text = pet.PetName
                        txtPetAge.Text = pet.Age.ToString()
                        txtPetWeight.Text = pet.Weight.ToString()
                        dtpPetBirthDay.Value = pet.Birthday
                        cbPetType.SelectedItem = pet.Type
                        cbPetVaccine.SelectedItem = pet.VaccinateStatus
                        cbProcedure.SelectedItem = pet.Procedure
                        If pet.NextVisit <> Nothing Then
                            dtpNextVisit.Value = pet.NextVisit
                        End If

                    End If
                Next
                Exit For
            End If
        Next
    End Sub

    'Update of PEts
    '- used for modifying or changing data values of pets
    Private Sub btnPetUpdate_Click(sender As Object, e As EventArgs) Handles btnPetUpdate.Click
        'Data validation
        If Not InputChecker() Then
            Exit Sub
        End If

        'Initialization
        Dim selectedRow As DataGridViewRow = dgvPetDetails.CurrentRow
        Dim selectedID As Integer = CInt(selectedRow.Cells(10).Value)
        Dim selectedName As String = selectedRow.Cells(0).Value
        Dim selectedAge As Integer = CInt(selectedRow.Cells(1).Value)
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        Dim bookedDate As List(Of Date) = GetAllBookedDates()

        'Iterates each of PetOwnerList (Outer-Loop)
        For Each ownerData As PetOwnerData In petOwnerList
            If ownerData.Id = selectedID Then
                Dim pets As List(Of Pet) = ownerData.petOwner.Pets

                'Iterates each of Pets (Inner-Loop)
                For Each pet As Pet In pets

                    'Changing database values based on controls value
                    If pet.PetName = selectedName Then
                        pet.PetName = txtPetName.Text
                        pet.Age = CInt(txtPetAge.Text)
                        pet.Weight = CDbl(txtPetWeight.Text)
                        pet.Birthday = dtpPetBirthDay.Value.Date
                        pet.Type = cbPetType.SelectedItem.ToString()
                        pet.VaccinateStatus = cbPetVaccine.SelectedItem.ToString()
                        pet.Procedure = cbProcedure.SelectedItem.ToString()
                        If dtpNextVisit.Checked = True Then
                            pet.NextVisit = dtpNextVisit.Value.Date
                            AddBookedDate(pet.NextVisit)
                        ElseIf dtpNextVisit.Checked = False Then
                            pet.NextVisit = Nothing
                        End If
                        pet.PetBill = CalculateCost(pet.Type, pet.Procedure)
                        If dtpAppointment.Checked = True Then
                            'Data validation
                            If dtpAppointment.Value.Date < DateTime.Today Then
                                MessageBox.Show("Invalid Appointment! Please input a valid date.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If dtpAppointment.Value.DayOfWeek = DayOfWeek.Sunday Then
                                MessageBox.Show("Appointments cannot be scheduled on Sundays.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            For Each d As Date In bookedDate
                                If dtpAppointment.Value.Date = d.Date Then
                                    MessageBox.Show("This date is already booked. Please select another date.", "Date Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Sub
                                End If
                            Next

                            ListOfBookedDates.Remove(pet.Appointment)
                            pet.Appointment = dtpAppointment.Value.Date
                            AddBookedDate(pet.Appointment)
                        End If
                    End If



                Next
                Exit For
            End If
        Next


        ClearPetFields()
        LoadPetToGrid()

        MessageBox.Show("Pet information has been updated successfully!", "Pet Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)


    End Sub

    'View Button
    '- accepts all check list of petowners
    Private Sub btnPetView_Click(sender As Object, e As EventArgs) Handles btnPetView.Click
        If clbPetOwners.CheckedItems.Count = 0 Then
            MessageBox.Show("Please select an owner to view their pets.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        pnlSelectPetOwners.Visible = False
        LoadPetToGrid()
    End Sub

    'Sub-procedure to add all petowner names in the checklistbox
    Private Sub ShowPets()
        clbPetOwners.Items.Clear()
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        For Each owner As PetOwnerData In petOwnerList
            clbPetOwners.Items.Add(owner.petOwner.Name)

        Next
        cbSelectAll.Checked = False
    End Sub

    'Pet Delete Button
    '- deletes desired Pet
    Private Sub btnPetDelete_Click(sender As Object, e As EventArgs) Handles btnPetDelete.Click

        Dim selectedRow As DataGridViewRow = dgvPetDetails.CurrentRow
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        Dim selectedID As Integer = CInt(selectedRow.Cells(10).Value)
        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete this owner?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)




        'Confimation
        '- prevents accidental deletion
        If result = DialogResult.Yes Then
            For Each owner As PetOwnerData In petOwnerList
                If owner.Id = selectedID Then
                    For Each pet As Pet In owner.petOwner.Pets
                        If owner.petOwner.Pets.Count = 1 Then
                            MessageBox.Show("Deletion not allowed. There must be at least one pet per owner.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                        If pet.PetName = txtPetName.Text Then
                            owner.petOwner.Pets.Remove(pet)
                            ListOfBookedDates.Remove(pet.Appointment)
                            ListOfBookedDates.Remove(pet.NextVisit)
                            Exit For
                        End If
                    Next
                End If
            Next

            MessageBox.Show("Pet deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPetToGrid()
        End If
    End Sub

    'Clear Button
    '- starts freshly in the controls
    Private Sub btnPetClear_Click(sender As Object, e As EventArgs)
        ClearPetFields()
    End Sub

    'Clear all petfields
    Public Sub ClearPetFields()
        txtPetAge.Clear()
        txtPetName.Clear()
        txtPetWeight.Clear()
        dtpNextVisit.Checked = False
        dtpPetBirthDay.Value = DateTime.Now
        cbPetType.SelectedItem = Nothing
        cbPetVaccine.SelectedItem = Nothing
        cbProcedure.SelectedItem = Nothing
        dtpAppointment.Checked = False
    End Sub

    'InputChecker Function
    Public Function InputChecker() As Boolean
        If txtPetName.Text = "" Or txtPetAge.Text = "" Or txtPetWeight.Text = "" Then
            MessageBox.Show("Please fill in all fields.", "Null Values", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Not IsNumeric(txtPetAge.Text) Then
            MessageBox.Show("Invalid Age! Please input numeric value", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Not IsNumeric(txtPetWeight.Text) Then
            MessageBox.Show("Invalid Weight! Please input numeric value", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If dtpPetBirthDay.Value.Date > DateTime.Now Then
            MessageBox.Show("Invalid Birthday! Please input a valid date.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If cbPetType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a pet type.", "Null Values", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If cbPetVaccine.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a vaccine status.", "Null Values", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If cbProcedure.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a procedure.", "Null Values", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True

    End Function

    'LoadPetToGrid Sub Procedure
    '- display data in DatagridView by rows and columns
    Public Sub LoadPetToGrid()
        dgvPetDetails.Rows.Clear()


        Dim selectedPetOwners As New List(Of String)

        For Each item In clbPetOwners.CheckedItems
            selectedPetOwners.Add(item.ToString())
        Next

        Dim petInfo As List(Of PetOwnerData) = GetAllPetOwnerData()

        For Each pet As PetOwnerData In petInfo

            Dim petOwner = pet.GetPetOwnerDetails()

            If selectedPetOwners.Contains(petOwner(1)) Then
                For Each p As Pet In pet.petOwner.Pets

                    Dim petDetails = p.GetPetDetails()
                    Dim dateVisited As String
                    If p.NextVisit = Nothing Then
                        dateVisited = "N/A"
                    Else
                        dateVisited = p.NextVisit.ToString("MM-dd-yyyy")
                    End If


                    dgvPetDetails.Rows.Add(
                        petDetails(0), petDetails(1), petDetails(2),
                        petDetails(3), petDetails(4), petDetails(5),
                        petDetails(9), petDetails(8), dateVisited, petOwner(1), petDetails(7)
                    )

                Next
            End If
        Next
        mcBookingDates.BoldedDates = GetAllBookedDates().ToArray()
    End Sub

    'Leaving Pet Form and goes back to checklistbox of petowners
    Public Sub ExitPetPanel()
        pnlSelectPetOwners.Visible = True
        dgvPetDetails.Rows.Clear()

    End Sub

    'Select All extra feature
    Private Sub cbSelectAll_CheckedChanged(sender As Object, e As EventArgs) Handles cbSelectAll.CheckedChanged
        If cbSelectAll.Checked Then
            For i As Integer = 0 To clbPetOwners.Items.Count - 1
                clbPetOwners.SetItemChecked(i, True)
            Next
        Else
            For i As Integer = 0 To clbPetOwners.Items.Count - 1
                clbPetOwners.SetItemChecked(i, False)
            Next
        End If
    End Sub



    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=End of Pet PANEL=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 11            ║
    ' ╚══════════════════════════════╝
    '<===========================================================Appointment PANEL============================================================>

    'Create Appointment
    Private Sub btnBookCreate_Click(sender As Object, e As EventArgs) Handles btnBookCreate.Click
        Dim ListOfBookedDates As List(Of Date) = Database.GetAllBookedDates()
        Dim selectedDate As Date = mcBookingDates.SelectionStart

        'Prevents Sunday from booking
        ' Data Validation
        If selectedDate.DayOfWeek = DayOfWeek.Sunday Then
            MessageBox.Show("Appointments cannot be scheduled on Sundays.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            mcBookingDates.SetDate(DateTime.Today)
            Exit Sub
        End If
        If selectedDate < DateTime.Today Then
            MessageBox.Show("Invalid Appointment! Please select a future date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            mcBookingDates.SetDate(DateTime.Today)
            Exit Sub
        End If
        If ListOfBookedDates.Contains(selectedDate) Then
            MessageBox.Show("This date is already booked.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        Else

            Dim fillOutForm As New FillOutForm(selectedDate)
            fillOutForm.Show()
            Me.Hide()
        End If
    End Sub

    'Refresh the DataGirdView and Calendar for precise information
    Private Sub btnAppointmentRefresh_Click(sender As Object, e As EventArgs)
        UpdateBooking()
    End Sub

    'Updates DataGridVIew Data and Calendar bolded dates
    Public Sub UpdateBooking()
        dgvAppointments.Rows.Clear()
        'Initialize
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        Dim bookDates As List(Of Date) = Database.GetAllBookedDates()

        'Iterates each of PetOwnerList
        For Each owner As PetOwnerData In petOwnerList
            Dim ownerDetails = owner.GetPetOwnerDetails()
            For Each pet As Pet In owner.petOwner.Pets
                Dim petDetails = pet.GetPetDetails

                dgvAppointments.Rows.Add(petDetails(9), petDetails(0), petDetails(8), petDetails(4), ownerDetails(1), petDetails(6))
            Next


        Next


        dgvAppointments.Sort(dgvAppointments.Columns("Column16"), System.ComponentModel.ListSortDirection.Ascending)

        mcBookingDates.BoldedDates = GetAllBookedDates().ToArray()

        Dim pastDates As New List(Of Date)

        'Removes previously bolded dates that is not existing anymore
        For Each finishedDate As Date In mcBookingDates.BoldedDates
            If finishedDate.Date < DateTime.Now.Date Then
                pastDates.Add(finishedDate)
                ListOfBookedDates.Remove(finishedDate)
            End If
        Next
        For Each pastDate As Date In pastDates

            mcBookingDates.RemoveBoldedDate(pastDate)
        Next
        dgvAppointments.Columns(0).DefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)

    End Sub









    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=End of Appointment PANEL=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=>

    ' ╔══════════════════════════════╗
    ' ║       Section: 12            ║
    ' ╚══════════════════════════════╝
    '<===========================================================Billing PANEL============================================================>

    'Display DataGridView for Billing SYstem
    Public Sub LoadBillingGrid()
        txtTotalCost.Enabled = False
        txtOwnerRecords.Enabled = False
        txtPetRecords.Enabled = False
        dgvPaymentRecords.Rows.Clear()
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()
        For Each owner As PetOwnerData In petOwnerList
            Dim ownerDetails = owner.GetPetOwnerDetails()
            For Each pet As Pet In owner.petOwner.Pets
                Dim petDetails = pet.GetPetDetails()
                Dim bill As Double = pet.PetBill
                Dim paymentStatus As String
                If pet.PetPaymentStatus = False Then
                    paymentStatus = "Unpaid"
                Else
                    paymentStatus = "Paid"
                End If

                dgvPaymentRecords.Rows.Add(ownerDetails(1), petDetails(0), petDetails(4), petDetails(8), bill.ToString("C2"), paymentStatus, petDetails(7))
                For Each row As DataGridViewRow In dgvPaymentRecords.Rows

                    Dim status As String = row.Cells(5).Value.ToString()

                    If status = "Paid" Then
                        row.DefaultCellStyle.BackColor = Color.FromArgb(144, 238, 144) 'Green
                        row.DefaultCellStyle.ForeColor = Color.Black
                    ElseIf status = "Unpaid" Then
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 99, 71) 'Red
                        row.DefaultCellStyle.ForeColor = Color.Black
                    End If
                Next

            Next
        Next
        dgvPaymentRecords.Columns(5).DefaultCellStyle.Font = New Font("Segoe UI", 12, FontStyle.Bold)

    End Sub

    'Given Payment Table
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

    'Displays selected rows in a readonly textbox for additional information
    Private Sub dgvPaymentRecords_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPaymentRecords.SelectionChanged
        Dim selectedrow As DataGridViewRow = dgvPaymentRecords.CurrentRow

        txtOwnerRecords.Text = selectedrow.Cells(0).Value.ToString()
        txtPetRecords.Text = selectedrow.Cells(1).Value.ToString()
        txtTotalCost.Text = selectedrow.Cells(4).Value.ToString()
        cbPaymentStatus.SelectedItem = selectedrow.Cells(5).Value.ToString()

    End Sub

    'Update
    '- modifying if customer is unpaid or paid
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim selectedRow As DataGridViewRow = dgvPaymentRecords.CurrentRow
        Dim selectedID As Integer = CInt(selectedRow.Cells(6).Value)
        Dim selectedName As String = selectedRow.Cells(1).Value
        Dim petOwnerList As List(Of PetOwnerData) = GetAllPetOwnerData()

        For Each ownerData As PetOwnerData In petOwnerList
            If ownerData.Id = selectedID Then
                Dim pets As List(Of Pet) = ownerData.petOwner.Pets

                For Each pet As Pet In pets
                    If pet.PetName = selectedName And pet.PetID = selectedID Then
                        If cbPaymentStatus.SelectedItem.ToString() = "Paid" Then
                            pet.PetPaymentStatus = True
                            MessageBox.Show("Payment status updated to Paid.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ElseIf cbPaymentStatus.SelectedItem.ToString() = "Unpaid" Then
                            pet.PetPaymentStatus = False
                            MessageBox.Show("Payment status updated to Unpaid.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("Please select a valid payment status.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If
                Next
            End If
        Next


        LoadBillingGrid()

    End Sub


    '<=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=/=End of Billing PANEL=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=\=>
End Class
