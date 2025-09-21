Public Module Database
    Private ListOfAccount As New List(Of Form1.Account)
    Private CustomerID As Integer = 101
    Private ListOfPetOwnerData As New List(Of Form2.PetOwnerData)
    Public ListOfBookedDates As New List(Of Date)

    'PetOwnerData Getter and Setter
    Public Sub AddPetOwnerData(allData As Form2.PetOwnerData)
        CustomerID += 1
        ListOfPetOwnerData.Add(allData)
    End Sub

    Public Function GetAllPetOwnerData() As List(Of Form2.PetOwnerData)
        Return ListOfPetOwnerData
    End Function

    'Booking Getter and Setter
    Public Sub AddBookedDate(availabeDate As Date)
        ListOfBookedDates.Add(availabeDate)
    End Sub

    Public Function GetAllBookedDates() As List(Of Date)
        Return ListOfBookedDates
    End Function

    Public Function GetCustomerID()
        Return CustomerID
    End Function

    Public Function GetAllAccounts() As List(Of Form1.Account)
        Return ListOfAccount
    End Function
    Public Sub AddAccount(addedAcc As Form1.Account)
        ListOfAccount.Add(addedAcc)

    End Sub



End Module
