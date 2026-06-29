'Imports MySql.Data.MySqlClient

'Public Class Form3
'    Dim conn As MySqlConnection = Koneksi()
'    Dim cmd As MySqlCommand
'    Dim da As MySqlDataAdapter
'    Dim ds As DataSet

'    Private Sub TampilkanDataPelanggan()
'        Try
'            If conn.State = ConnectionState.Closed Then conn.Open()

'            ' Query ambil data dari tabel pengguna
'            Dim q As String = "
'                SELECT 
'                    id_pengguna AS 'ID Pelanggan',
'                    nama_lengkap AS 'Nama Lengkap',
'                    email AS 'Email',
'                    no_telepon AS 'Nomor Telepon',
'                    role AS 'Role',
'                    created_at AS 'Dibuat Pada'
'                FROM pengguna
'                WHERE role = 'pelanggan'
'                ORDER BY nama_lengkap ASC
'            "

'            ' Isi DataSet dan tampilkan di DataGridView
'            da = New MySqlDataAdapter(q, conn)
'            ds = New DataSet()
'            da.Fill(ds, "pengguna")
'            DataGridView1.DataSource = ds.Tables("pengguna")

'            ' Atur tampilan DataGridView
'            With DataGridView1
'                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
'                .EnableHeadersVisualStyles = False
'                .ColumnHeadersDefaultCellStyle.BackColor = Color.Maroon
'                .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
'                .ColumnHeadersDefaultCellStyle.Font = New Font("Arial Rounded MT", 11, FontStyle.Bold)
'                .DefaultCellStyle.ForeColor = Color.Black
'                .DefaultCellStyle.SelectionBackColor = Color.LightGray
'                .DefaultCellStyle.SelectionForeColor = Color.Maroon
'            End With

'        Catch ex As Exception
'            MsgBox("Error tampil data pelanggan: " & ex.Message, MsgBoxStyle.Critical, "Kesalahan")
'        Finally
'            If conn.State = ConnectionState.Open Then conn.Close()
'        End Try
'    End Sub

'    Private Sub GenerateIdPelanggan()
'        Try
'            If conn.State = ConnectionState.Closed Then conn.Open()

'            ' Ambil ID terakhir dari tabel pengguna untuk role pelanggan
'            Dim query As String = "
'            SELECT id_pengguna 
'            FROM pengguna 
'            WHERE role = 'pelanggan' 
'            ORDER BY id_pengguna DESC 
'            LIMIT 1
'        "

'            Dim cmd As New MySqlCommand(query, conn)
'            Dim lastId As Object = cmd.ExecuteScalar()

'            Dim nextNumber As Integer
'            Dim newId As String

'            If lastId IsNot Nothing Then
'                ' Jika id_pengguna disimpan dalam format CUST-001
'                Dim lastNumber As Integer
'                If Integer.TryParse(lastId.ToString().Replace("CUST-", ""), lastNumber) Then
'                    nextNumber = lastNumber + 1
'                Else
'                    nextNumber = 1
'                End If
'            Else
'                ' Kalau belum ada data pelanggan sama sekali
'                nextNumber = 1
'            End If

'            ' Format ID menjadi CUST-001, CUST-002, dst
'            newId = "CUST-" & nextNumber.ToString("D3")
'            tbxIdPelanggan.Text = newId

'        Catch ex As Exception
'            MessageBox.Show("Gagal membuat ID pelanggan otomatis: " & ex.Message,
'                        "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        Finally
'            If conn.State = ConnectionState.Open Then conn.Close()
'        End Try
'    End Sub

'    'Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
'    '    ' kode insert data ke tabel pengguna
'    '    MessageBox.Show("Data pelanggan berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

'    '    ' generate id baru untuk input berikutnya
'    '    GenerateIdPelanggan()
'    'End Sub


'    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        TampilkanDataPelanggan()
'        GenerateIdPelanggan()
'    End Sub

'End Class


'Imports MySql.Data.MySqlClient

'Public Class Form3
'    Dim conn As MySqlConnection = Koneksi()
'    Dim cmd As MySqlCommand
'    Dim da As MySqlDataAdapter
'    Dim ds As DataSet

'    '=== FUNGSI MENAMPILKAN DATA PELANGGAN ===
'    Private Sub TampilkanDataPelanggan()
'        Try
'            If conn.State = ConnectionState.Closed Then conn.Open()

'            Dim q As String = "
'                SELECT 
'                    id_pengguna AS 'ID Pelanggan',
'                    nama_lengkap AS 'Nama Lengkap',
'                    email AS 'Email',
'                    no_telepon AS 'Nomor Telepon',
'            "

'            da = New MySqlDataAdapter(q, conn)
'            ds = New DataSet()
'            da.Fill(ds, "pengguna")
'            DataGridView1.DataSource = ds.Tables("pengguna")

'            With DataGridView1
'                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
'            End With

'        Catch ex As Exception
'            MsgBox("Error tampil data pelanggan: " & ex.Message, MsgBoxStyle.Critical, "Kesalahan")
'        Finally
'            If conn.State = ConnectionState.Open Then conn.Close()
'        End Try
'    End Sub


'    '=== FUNGSI GENERATE ID OTOMATIS ===
'    Private Sub GenerateIdPelanggan()
'        Try
'            If conn.State = ConnectionState.Closed Then conn.Open()

'            Dim query As String = "
'                SELECT id_pengguna 
'                FROM pengguna 
'            "

'            Dim cmd As New MySqlCommand(query, conn)
'            Dim lastId As Object = cmd.ExecuteScalar()
'            Dim nextNumber As Integer
'            Dim newId As String

'            If lastId IsNot Nothing Then
'                Dim lastNumber As Integer
'                If Integer.TryParse(lastId.ToString().Replace("CUST-", ""), lastNumber) Then
'                    nextNumber = lastNumber + 1
'                Else
'                    nextNumber = 1
'                End If
'            Else
'                nextNumber = 1
'            End If

'            newId = "CUST-" & nextNumber.ToString("D3")
'            tbxIdPelanggan.Text = newId

'        Catch ex As Exception
'            MessageBox.Show("Gagal membuat ID pelanggan otomatis: " & ex.Message)
'        Finally
'            If conn.State = ConnectionState.Open Then conn.Close()
'        End Try
'    End Sub


'    '=== EVENT LOAD FORM ===
'    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        TampilkanDataPelanggan()
'        GenerateIdPelanggan()
'    End Sub


'    '=== TOMBOL SIMPAN ===
'    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
'        Try
'            If conn.State = ConnectionState.Closed Then conn.Open()

'            Dim query As String = "
'                INSERT INTO pengguna (id_pengguna, nama_lengkap, email, no_telepon)
'                VALUES (@id, @nama, @email, @nohp)
'            "

'            cmd = New MySqlCommand(query, conn)
'            cmd.Parameters.AddWithValue("@id", tbxIdPelanggan.Text)
'            cmd.Parameters.AddWithValue("@nama", tbxNamaPelanggan.Text)
'            cmd.Parameters.AddWithValue("@email", tbxEmail.Text)
'            cmd.Parameters.AddWithValue("@nohp", tbxNoHP.Text)

'            Dim result As Integer = cmd.ExecuteNonQuery()

'            If result > 0 Then
'                MessageBox.Show("Data pelanggan berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                TampilkanDataPelanggan()
'                GenerateIdPelanggan()
'                BersihkanForm()
'            Else
'                MessageBox.Show("Gagal menyimpan data pelanggan!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            End If

'        Catch ex As Exception
'            MessageBox.Show("Error saat menyimpan data pelanggan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        Finally
'            If conn.State = ConnectionState.Open Then conn.Close()
'        End Try
'    End Sub


'    '=== FUNGSI RESET FORM ===
'    Private Sub BersihkanForm()
'        tbxNamaPelanggan.Clear()
'        tbxEmail.Clear()
'        tbxNoHP.Clear()
'    End Sub

'End Class

Imports MySql.Data.MySqlClient

Public Class Form3
    Dim conn As MySqlConnection = Koneksi()
    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim ds As DataSet

    '=== TAMPIL DATA ===
    Private Sub TampilkanDataPelanggan()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim q As String = "
                SELECT 
                    id_pengguna AS 'ID Pelanggan',
                    nama_lengkap AS 'Nama Lengkap',
                    email AS 'Email',
                    no_telepon AS 'Nomor Telepon'
                FROM pengguna
                ORDER BY nama_lengkap ASC
            "

            da = New MySqlDataAdapter(q, conn)
            ds = New DataSet()
            da.Fill(ds, "pengguna")
            DataGridView1.DataSource = ds.Tables("pengguna")

        Catch ex As Exception
            MsgBox("Error tampil data pelanggan: " & ex.Message, MsgBoxStyle.Critical, "Kesalahan")
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    '=== GENERATE ID ===
    Private Sub GenerateIdPelanggan()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "
                SELECT id_pengguna 
                FROM pengguna 
                ORDER BY id_pengguna DESC 
                LIMIT 1
            "

            Dim cmd As New MySqlCommand(query, conn)
            Dim lastId As Object = cmd.ExecuteScalar()
            Dim nextNumber As Integer
            Dim newId As String

            If lastId IsNot Nothing Then
                Dim lastNumber As Integer
                If Integer.TryParse(lastId.ToString().Replace("CUST-", ""), lastNumber) Then
                    nextNumber = lastNumber + 1
                Else
                    nextNumber = 1
                End If
            Else
                nextNumber = 1
            End If

            newId = "CUST-" & nextNumber.ToString("D3")
            tbxIdPelanggan.Text = newId

        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID pelanggan otomatis: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    '=== LOAD FORM ===
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilkanDataPelanggan()
        GenerateIdPelanggan()
    End Sub


    '=== SIMPAN DATA ===
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Try
            ' === Validasi input ===
            If tbxNamaPelanggan.Text.Trim() = "" Then
                MessageBox.Show("Nama pelanggan tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbxNamaPelanggan.Focus()
                Exit Sub
            End If

            If tbxEmail.Text.Trim() = "" Then
                MessageBox.Show("Email tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbxEmail.Focus()
                Exit Sub
            End If

            If tbxNoHP.Text.Trim() = "" Then
                MessageBox.Show("Nomor HP tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbxNoHP.Focus()
                Exit Sub
            End If

            ' Validasi agar nomor HP hanya angka
            If Not IsNumeric(tbxNoHP.Text) Then
                MessageBox.Show("Nomor HP harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbxNoHP.Focus()
                Exit Sub
            End If
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' --- JIKA KOLOM PASSWORD, ROLE, CREATED_AT MASIH NOT NULL ---
            ' --- gunakan query ini ---
            Dim query As String = "
                INSERT INTO pengguna (id_pengguna, nama_lengkap, email, no_telepon, password, role, created_at)
                VALUES (@id, @nama, @email, @nohp, '', 'pelanggan', NOW())
            "

            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", tbxIdPelanggan.Text)
            cmd.Parameters.AddWithValue("@nama", tbxNamaPelanggan.Text)
            cmd.Parameters.AddWithValue("@email", tbxEmail.Text)
            cmd.Parameters.AddWithValue("@nohp", tbxNoHP.Text)

            Dim result As Integer = cmd.ExecuteNonQuery()

            If result > 0 Then
                MessageBox.Show("Data pelanggan berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilkanDataPelanggan()
                GenerateIdPelanggan()
                BersihkanForm()
            Else
                MessageBox.Show("Gagal menyimpan data pelanggan!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As MySqlException
            MessageBox.Show("Error MySQL: " & ex.Number & " - " & ex.Message)
        Catch ex As Exception
            MessageBox.Show("Error umum: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    '=== BERSIHKAN FORM ===
    Private Sub BersihkanForm()
        tbxNamaPelanggan.Clear()
        tbxEmail.Clear()
        tbxNoHP.Clear()
    End Sub

End Class
