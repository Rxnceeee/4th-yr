Imports System.Security.Cryptography

' Passwords are never stored. Only a salted hash is, and it cannot be turned back into the password.
Module Passwords

    Public Function NewSalt() As Byte()
        Dim salt(15) As Byte
        Using random As New RNGCryptoServiceProvider()
            random.GetBytes(salt)
        End Using
        Return salt
    End Function

    Public Function Hash(ByVal password As String, ByVal salt() As Byte) As Byte()
        Using derive As New Rfc2898DeriveBytes(password, salt, 100000)
            Return derive.GetBytes(20)
        End Using
    End Function

End Module
