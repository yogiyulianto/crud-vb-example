Imports Mysqlx.XDevAPI.Common

Public Class Form1
    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProductData()
    End Sub

    Private Sub LoadProductData()
        Try
            Dim users As DataTable = DatabaseHelper.GetAllProducts()
            Dim dgvUsers1 As DataGridView = dgvProducts
            dgvUsers1.DataSource = users
            dgvProducts.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat mengambil data product: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim nama As String = tbNama.Text.Trim()
        Dim deskripsi As String = tbDeskripsi.Text.Trim()
        Dim tanggal As Date = DateTime.Now
        Dim result As Integer = 0

        If String.IsNullOrEmpty(nama) OrElse String.IsNullOrEmpty(deskripsi) Then
            MessageBox.Show("Nama atau Deskripsi wajib diisi!")
        End If

        Console.WriteLine(nama, deskripsi, tanggal)

        If DatabaseHelper.InsertProduct(nama, deskripsi, tanggal) Then
            ClearForm()
            LoadProductData()
            MessageBox.Show("Berhasil menambahkan product")
        End If
    End Sub

    Private Sub ClearForm()
        tbNama.Clear()
        tbDeskripsi.Clear()
        If dgvProducts.SelectedRows.Count > 0 Then
            dgvProducts.ClearSelection()
        End If
    End Sub
End Class
