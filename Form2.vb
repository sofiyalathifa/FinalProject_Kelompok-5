Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class Form2
    Public Username As String

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome back, " & Username & " 👋"
    End Sub

    Private Sub lblPelanggan_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblPelanggan.LinkClicked
        ' Kode untuk membuka Form2
        Dim f3 As New Form3()
        f3.Show() ' Jika ingin form baru terbuka tanpa menutup form ini
        Me.Hide() ' atau Me.Close() jika ingin benar-benar menutup form lama

    End Sub
End Class