Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection

    Public Sub ResetFormLogin()
        tbxUsername.Clear()
        tbxPassword.Clear()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Panggil fungsi koneksi dari module modKoneksi
        conn = Koneksi()
        If conn.State = ConnectionState.Open Then
            Console.WriteLine("Koneksi berhasil!")
        Else
            Console.WriteLine("Koneksi gagal.")
        End If
        'Pastikan untuk menutup koneksi setelah selesai digunakan
        conn.Close()

        'Try
        '    conn = Koneksi()
        '    If conn.State = ConnectionState.Open Then
        '        MessageBox.Show("Koneksi ke database berhasil!")
        '    End If
        'Catch ex As Exception
        '    MessageBox.Show("Gagal koneksi: " & ex.Message)
        'End Try

        tbxPassword.PasswordChar = "•"
    End Sub
    Private Function AuthenticateUser(username As String, password As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password"
        'Panggil koneksi dari modul modKoneksi
        Dim conn As MySqlConnection = Koneksi()
        Using command As New MySqlCommand(query, conn)
            ' Parameterisasi query untuk mencegah SQL Injection
            command.Parameters.AddWithValue("@username", username)
            command.Parameters.AddWithValue("@password", password)
            Try
                'Eksekusi query dan ambil hasilnya
                Dim result As Integer = Convert.ToInt32(command.ExecuteScalar())
                'Jika hasilnya lebih besar dari 0, user ditemukan
                Return result > 0
            Catch ex As MySqlException
                MessageBox.Show("Error saat login: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                'Pastikan koneksi ditutup
                conn.Close()
            End Try
        End Using
    End Function

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Hapus semua error sebelumnya
        ErrorProvider1.Clear()
        ErrorProvider2.Clear()

        Dim username As String = tbxUsername.Text.Trim()
        Dim password As String = tbxPassword.Text.Trim()
        Dim isValid As Boolean = True

        ' Validasi Username
        If String.IsNullOrEmpty(username) Then
            ErrorProvider1.SetError(tbxUsername, "Username tidak boleh kosong!")
            isValid = False
        End If

        ' Validasi Password
        If String.IsNullOrEmpty(password) Then
            ErrorProvider2.SetError(tbxPassword, "Password tidak boleh kosong!")
            isValid = False
        End If

        ' Jika validasi gagal, keluar dari sub
        If Not isValid Then
            MessageBox.Show("Lengkapi data login terlebih dahulu sebelum melanjutkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Jika validasi lolos → lanjut autentikasi user
        If AuthenticateUser(username, password) Then
            MessageBox.Show("Login berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            Form2.Username = username
            Form2.Show()
        Else
            ErrorProvider1.SetError(tbxUsername, "Username atau password salah!")
            ErrorProvider2.SetError(tbxPassword, "Username atau password salah!")
            MessageBox.Show("Username atau password yang Anda masukkan salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            tbxPassword.Clear()
            tbxPassword.Focus()
        End If

        ErrorProvider1.BlinkRate = 500
        ErrorProvider1.BlinkStyle = ErrorBlinkStyle.BlinkIfDifferentError

        ErrorProvider2.BlinkRate = 500
        ErrorProvider2.BlinkStyle = ErrorBlinkStyle.BlinkIfDifferentError
    End Sub

    Private Sub tbxUsername_TextChanged(sender As Object, e As EventArgs) Handles tbxUsername.TextChanged
        ErrorProvider1.Clear()
    End Sub

    Private Sub tbxPassword_TextChanged(sender As Object, e As EventArgs) Handles tbxPassword.TextChanged
        ErrorProvider2.Clear()
    End Sub

    Private Sub cbxTampilkan_CheckedChanged(sender As Object, e As EventArgs) Handles cbxTampilkan.CheckedChanged
        If cbxTampilkan.Checked Then
            tbxPassword.PasswordChar = ControlChars.NullChar   ' tampilkan password
        Else
            tbxPassword.PasswordChar = "•"                     ' sembunyikan password
        End If
    End Sub

End Class
