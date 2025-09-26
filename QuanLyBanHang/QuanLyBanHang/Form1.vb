Imports System.Data.SqlClient

Public Class Form1

    Dim dsHang As New List(Of String)
    Dim tongTien As Double = 0
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim connStr As String = "Data Source=LAPTOP-30VUPPLQ\SQLEXPRESS01;Initial Catalog=QLBanHang;Integrated Security=True;TrustServerCertificate=True"
    Dim conn As New SqlConnection(connStr)

    Private Sub Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load dữ liệu cho các combobox
        LoadComboBox("SELECT MaKH FROM KhachHang", cboMaKH)
        LoadComboBox("SELECT MaNV FROM NhanVien", cboMaNV)
        LoadComboBox("SELECT MaHang FROM HangHoa", cboMaHang)
    End Sub

    Private Sub LoadComboBox(sql As String, cbo As ComboBox)
        da = New SqlDataAdapter(sql, conn)
        dt = New DataTable
        da.Fill(dt)
        cbo.DataSource = dt
        cbo.DisplayMember = dt.Columns(0).ColumnName
        cbo.ValueMember = dt.Columns(0).ColumnName
    End Sub
    Private Sub cboMaKH_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMaKH.SelectedIndexChanged
        If cboMaKH.SelectedValue Is Nothing Then Exit Sub

        Try
            Dim cmd As New SqlCommand("SELECT TenKH, DiaChi, DienThoai FROM KhachHang WHERE MaKH=@MaKH", conn)
            cmd.Parameters.AddWithValue("@MaKH", cboMaKH.SelectedValue.ToString())

            conn.Open()
            Dim rd As SqlDataReader = cmd.ExecuteReader()
            If rd.Read() Then
                TxttenKH.Text = rd("TenKH").ToString()
                txtDiaChi.Text = rd("DiaChi").ToString()
                txtDienThoai.Text = rd("DienThoai").ToString()
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi lấy thông tin khách hàng: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
    Private Sub cboMaNV_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMaNV.SelectedIndexChanged
        If cboMaNV.SelectedValue Is Nothing Then Exit Sub

        Try
            Dim cmd As New SqlCommand("SELECT TenNV FROM NhanVien WHERE MaNV=@MaNV", conn)
            cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedValue.ToString())

            conn.Open()
            Dim rd As SqlDataReader = cmd.ExecuteReader()
            If rd.Read() Then
                txttenNV.Text = rd("TenNV").ToString()
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi lấy thông tin nhân viên: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
    Private Sub cboMaHang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMaHang.SelectedIndexChanged
        If cboMaHang.SelectedValue Is Nothing Then Exit Sub
        Try
            Dim cmd As New SqlCommand("SELECT TenHang, DonGia FROM HangHoa WHERE MaHang=@MaHang", conn)
            cmd.Parameters.AddWithValue("@MaHang", cboMaHang.SelectedValue.ToString())

            conn.Open()
            Dim rd As SqlDataReader = cmd.ExecuteReader()
            If rd.Read() Then
                txtTenHang.Text = rd("TenHang").ToString()
                txtDonGia.Text = rd("DonGia").ToString()
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi lấy thông tin hàng hóa: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnThemHoaDon_Click(sender As Object, e As EventArgs) Handles btnThemHoaDon.Click
        LamMoiHoaDon()
        MessageBox.Show("Đã tạo mới hóa đơn, mời nhập thông tin chi tiết.")
    End Sub

    Private Sub LamMoiHoaDon()
        txtMaHD.Clear()
        cboMaKH.SelectedIndex = -1
        TxttenKH.Clear()
        txtDiaChi.Clear()
        txtDienThoai.Clear()
        cboMaNV.SelectedIndex = -1
        txttenNV.Clear()
        dtNgay.Value = Date.Now

        cboMaHang.SelectedIndex = -1
        txtTenHang.Clear()
        txtSoLuong.Clear()
        txtDonGia.Clear()
        txtGiamGia.Clear()

        dsHang.Clear()
        tongTien = 0
        txtTongTien.Clear()
        txtBangChu.Clear()
        lstDanhSach.Items.Clear()
    End Sub


    Private Sub txtGiamGia_Leave(sender As Object, e As EventArgs) Handles txtGiamGia.Leave
        ThemHang()
    End Sub

    Private Sub ThemHang()
        Try
            Dim sl As Integer = If(txtSoLuong.Text = "", 0, Integer.Parse(txtSoLuong.Text))
            Dim dg As Double = If(txtDonGia.Text = "", 0, Double.Parse(txtDonGia.Text))
            Dim gg As Double = If(txtGiamGia.Text = "", 0, Double.Parse(txtGiamGia.Text))

            If cboMaHang.Text = "" Or sl <= 0 Or dg <= 0 Then Exit Sub

            Dim tt As Double = sl * dg - (sl * dg * gg / 100)


            Dim dong As String = String.Format("{0,-10}{1,-15}{2,5}{3,10:N0}{4,8}%{5,12:N0}",
                                               cboMaHang.Text, txtTenHang.Text, sl, dg, gg, tt)
            dsHang.Add(dong)


            tongTien += tt
            txtTongTien.Text = tongTien.ToString("N0")
            txtBangChu.Text = So_chu(tongTien)


            cboMaHang.SelectedIndex = -1
            txtTenHang.Clear()
            txtSoLuong.Clear()
            txtDonGia.Clear()
            txtGiamGia.Clear()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm hàng: " & ex.Message)
        End Try
    End Sub


    Private Sub btnInHoaDon_Click(sender As Object, e As EventArgs) Handles BtnInHoaDon.Click
        lstDanhSach.Items.Clear()

        lstDanhSach.Items.Add("====== HÓA ĐƠN BÁN HÀNG ======")
        lstDanhSach.Items.Add("Mã HĐ: " & txtMaHD.Text)
        lstDanhSach.Items.Add("Ngày: " & dtNgay.Value.ToString("dd/MM/yyyy"))
        lstDanhSach.Items.Add("Khách hàng: " & TxttenKH.Text)
        lstDanhSach.Items.Add("Địa chỉ: " & txtDiaChi.Text)
        lstDanhSach.Items.Add("Điện thoại: " & txtDienThoai.Text)
        lstDanhSach.Items.Add("------------------------------------------")
        lstDanhSach.Items.Add(String.Format("{0,-10}{1,-15}{2,5}{3,10}{4,8}{5,12}", "Mã", "Tên hàng", "SL", "Đơn giá", "GG", "Thành tiền"))
        lstDanhSach.Items.Add("-------------------------------------------------------------------")

        For Each dong As String In dsHang
            lstDanhSach.Items.Add(dong)
        Next

        lstDanhSach.Items.Add("-------------------------------------------------------------------")
        lstDanhSach.Items.Add("Tổng Cộng: " & txtTongTien.Text)
        lstDanhSach.Items.Add("Bằng chữ: " & txtBangChu.Text)
        lstDanhSach.Items.Add("==========================================")
    End Sub


    Private Function So_chu(ByVal gNum As Double) As String
        If gNum = 0 Then Return "Không đồng"

        Dim so() As String = {"không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"}
        Dim hang() As String = {"", "nghìn", "triệu", "tỷ"}

        Dim s As String = ""
        Dim i As Integer = 0
        Dim num As Double = gNum

        While num > 0
            Dim block As Integer = num Mod 1000
            If block > 0 Then
                Dim blockStr As String = DocBlock(block, so)
                s = blockStr & " " & hang(i) & " " & s
            End If
            num = Int(num / 1000)
            i += 1
        End While

        Return StrConv(s.Trim() & " đồng", VbStrConv.ProperCase)
    End Function

    Private Function DocBlock(ByVal num As Integer, so() As String) As String
        Dim s As String = ""
        Dim tram As Integer = Int(num / 100)
        Dim chuc As Integer = Int((num Mod 100) / 10)
        Dim donvi As Integer = num Mod 10

        If tram > 0 Then
            s &= so(tram) & " trăm "
        End If

        If chuc > 1 Then
            s &= so(chuc) & " mươi "
            If donvi = 1 Then
                s &= "mốt"
            ElseIf donvi = 5 Then
                s &= "lăm"
            ElseIf donvi > 0 Then
                s &= so(donvi)
            End If
        ElseIf chuc = 1 Then
            s &= "mười "
            If donvi = 5 Then
                s &= "lăm"
            ElseIf donvi > 0 Then
                s &= so(donvi)
            End If
        ElseIf chuc = 0 AndAlso donvi > 0 Then
            s &= "lẻ " & so(donvi)
        End If

        Return s
    End Function

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()   ' Đóng form hiện tại
        ' Application.Exit()  ' Nếu bạn muốn thoát toàn bộ ứng dụng
    End Sub

End Class