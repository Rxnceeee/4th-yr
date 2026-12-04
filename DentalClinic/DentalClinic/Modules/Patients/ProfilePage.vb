Imports System.Data.SqlClient

' What a logged-in patient sees first: their own profile, history and PDF files. Nothing can be changed here.
Public Class ProfilePage

    Private Sub ProfilePage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim patient As DataRow = PatientRepository.GetOne(CurrentPatientId)
            lblName.Text = patient("FullName").ToString()
            lblInfo.Text = "Birth date" & vbCrLf & CDate(patient("BirthDate")).ToString("MMMM d, yyyy") & vbCrLf & vbCrLf & _
                "Phone" & vbCrLf & patient("Phone").ToString() & vbCrLf & vbCrLf & _
                "Allergies and notes" & vbCrLf & If(patient("Notes").ToString() = "", "None", patient("Notes").ToString())
            lblInfo.Top = lblName.Bottom + 14
            HistoryForm.ShowRecords(dgvHistory, CurrentPatientId)
            HistoryForm.ShowFiles(dgvFiles, CurrentPatientId)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnOpenFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenFile.Click
        HistoryForm.OpenSelectedFile(dgvFiles)
    End Sub

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvHistory.DataBindingComplete, dgvFiles.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

End Class
