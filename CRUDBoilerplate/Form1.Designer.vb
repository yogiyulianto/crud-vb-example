<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        dgvProducts = New DataGridView()
        btnAdd = New Button()
        tbNama = New TextBox()
        tbDeskripsi = New TextBox()
        btnEdit = New Button()
        btnHapus = New Button()
        CType(dgvProducts, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvProducts
        ' 
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProducts.Location = New Point(34, 108)
        dgvProducts.Name = "dgvProducts"
        dgvProducts.Size = New Size(733, 330)
        dgvProducts.TabIndex = 0
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(692, 68)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 23)
        btnAdd.TabIndex = 1
        btnAdd.Text = "Tambah Data"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' tbNama
        ' 
        tbNama.Location = New Point(34, 69)
        tbNama.Name = "tbNama"
        tbNama.PlaceholderText = "Nama"
        tbNama.Size = New Size(155, 23)
        tbNama.TabIndex = 2
        ' 
        ' tbDeskripsi
        ' 
        tbDeskripsi.Location = New Point(206, 69)
        tbDeskripsi.Name = "tbDeskripsi"
        tbDeskripsi.PlaceholderText = "Deskripsi"
        tbDeskripsi.Size = New Size(288, 23)
        tbDeskripsi.TabIndex = 4
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(611, 69)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(75, 23)
        btnEdit.TabIndex = 5
        btnEdit.Text = "Ubah"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = SystemColors.ButtonHighlight
        btnHapus.Location = New Point(530, 69)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(75, 23)
        btnHapus.TabIndex = 6
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(tbDeskripsi)
        Controls.Add(tbNama)
        Controls.Add(btnAdd)
        Controls.Add(dgvProducts)
        Name = "Form1"
        Text = "Form1"
        CType(dgvProducts, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvProducts As DataGridView
    Friend WithEvents btnAdd As Button
    Friend WithEvents tbNama As TextBox
    Friend WithEvents tbDeskripsi As TextBox
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button

End Class
