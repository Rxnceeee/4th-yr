Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

' Settings shared by the whole program.
' The module is called Globals because "Global" is a reserved word in VB.
Module Globals

    ' --- Database connection ---
    ' These are the defaults. Each PC can save its own server in the Server Connection window.
    Public DatabaseName As String = "DentalClinicDB"
    Public ServerName As String = ".\SQL2019"
    Public SqlUser As String = "" ' empty = use the Windows account (server PC only)
    Public SqlPassword As String = ""

    ' --- Logged-in user ---
    Public CurrentUserId As Integer
    Public CurrentUserName As String = ""
    Public CurrentPatientId As Integer ' only for the Patient role
    Public CurrentRole As String = "" ' Admin, Staff, Dentist or Patient

    Public DentistReady As Boolean ' True while a dentist takes patients from the queue

    ' --- Clinic details printed on receipts ---
    Public Const ClinicName As String = "Dental Clinic"
    Public Const ClinicTagline As String = "Clinic management system" ' shown under the name in the side menu
    Public Const ClinicAddress As String = ""
    Public Const ClinicTin As String = ""
    Public Const ReceiptNote As String = "This is not a BIR invoice."

    ' --- Pesos ---
    Public ReadOnly PesoFormat As String = ChrW(8369) & "#,##0.00"

    Public Function Peso(ByVal amount As Decimal) As String
        Return amount.ToString(PesoFormat)
    End Function

    Public Function ConnectionString() As String
        Dim builder As New SqlConnectionStringBuilder()
        builder.DataSource = ServerName
        builder.InitialCatalog = DatabaseName
        builder.ConnectTimeout = 5
        builder.Encrypt = True
        builder.TrustServerCertificate = True
        If SqlUser = "" Then
            builder.IntegratedSecurity = True
        Else
            builder.UserID = SqlUser
            builder.Password = SqlPassword
        End If
        Return builder.ConnectionString
    End Function

    ' The saved connection is encrypted, and only this Windows account can read it.
    Private Function ConnectionFile() As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DentalClinic\connection.dat")
    End Function

    Public Sub LoadConnection()
        If Not File.Exists(ConnectionFile()) Then Return
        Try
            Dim data() As Byte = ProtectedData.Unprotect(File.ReadAllBytes(ConnectionFile()), Nothing, DataProtectionScope.CurrentUser)
            Dim parts() As String = Encoding.UTF8.GetString(data).Split(ControlChars.Lf)
            ServerName = parts(0)
            SqlUser = parts(1)
            SqlPassword = parts(2)
        Catch ex As CryptographicException
            ' Saved by another Windows account: keep the defaults and ask again.
        End Try
    End Sub

    Public Sub SaveConnection()
        Dim data() As Byte = Encoding.UTF8.GetBytes(ServerName & vbLf & SqlUser & vbLf & SqlPassword)
        Directory.CreateDirectory(Path.GetDirectoryName(ConnectionFile()))
        File.WriteAllBytes(ConnectionFile(), ProtectedData.Protect(data, Nothing, DataProtectionScope.CurrentUser))
    End Sub

End Module
