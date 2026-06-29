Imports MySql.Data.MySqlClient

Module ModuleKoneksi
    'Dim conn As MySqlConnection
    'Dim ds As DataSet
    'Dim da As New MySqlDataAdapter
    ''Deklarasi variabel koneksi string untuk digunakan dalam seluruh aplikasi
    'Private connectionString As String = "server=localhost;user id=root;" & "password=;database=basisdata"
    '' Fungsi untuk mendapatkan objek MySqlConnection
    'Public Function Koneksi() As MySqlConnection
    '    Dim conn As New MySqlConnection(connectionString)
    '    Try
    '        ' Buka koneksi
    '        conn.Open()
    '    Catch ex As MySqlException
    '        'Jika gagal koneksi, tampilkan pesan error
    '        MessageBox.Show("Error: " & ex.Message)
    '    End Try
    '    'Kembalikan objek koneksi yang sudah dibuka
    '    Return conn
    'End Function

    'Deklarasi variabel koneksi string untuk digunakan dalam seluruh aplikasi
    Private connectionString As String = "server=localhost;user id=root;" & "password=zahra22; database=reservasi_badminton2;"
    ' Fungsi untuk mendapatkan objek MySqlConnection
    Public Function Koneksi() As MySqlConnection
        Dim conn As New MySqlConnection(connectionString)
        Try
            ' Buka koneksi
            conn.Open()
        Catch ex As MySqlException
            'Jika gagal koneksi, tampilkan pesan error
            MessageBox.Show("Error: " & ex.Message)
        End Try
        'Kembalikan objek koneksi yang sudah dibuka
        Return conn
    End Function

End Module
