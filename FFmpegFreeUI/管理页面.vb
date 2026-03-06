Imports System.Drawing
Imports System.Windows.Forms

Public Class 管理页面
    Inherits Form

    Private ReadOnly DataGrid As New DataGridView()
    Private ReadOnly 详情文本框 As New RichTextBox()
    Private ReadOnly 搜索输入框 As New TextBox()
    Private ReadOnly 状态筛选框 As New ComboBox()
    Private ReadOnly 起始日期 As New DateTimePicker()
    Private ReadOnly 结束日期 As New DateTimePicker()
    Private ReadOnly 指标标签1 As New Label()
    Private ReadOnly 指标标签2 As New Label()
    Private ReadOnly 指标标签3 As New Label()
    Private ReadOnly 指标标签4 As New Label()

    Public Sub New()
        Me.Text = "管理页面 UI"
        Me.Size = New Size(1240, 780)
        Me.MinimumSize = New Size(1080, 700)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(18, 18, 18)
        Me.ForeColor = Color.Gainsboro

        构建布局()
        初始化数据()
    End Sub

    Private Sub 构建布局()
        Dim 根布局 As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Me.BackColor
        }
        根布局.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220))
        根布局.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Me.Controls.Add(根布局)

        根布局.Controls.Add(创建左侧导航区(), 0, 0)
        根布局.Controls.Add(创建右侧内容区(), 1, 0)
    End Sub

    Private Function 创建左侧导航区() As Control
        Dim 左侧容器 As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(25, 25, 25),
            .Padding = New Padding(16)
        }

        Dim 标题 As New Label With {
            .Dock = DockStyle.Top,
            .Text = "管理中心",
            .Height = 52,
            .Font = New Font("Microsoft YaHei UI", 16, FontStyle.Bold),
            .ForeColor = Color.White,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        左侧容器.Controls.Add(标题)

        Dim 菜单容器 As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .Padding = New Padding(0, 12, 0, 0),
            .BackColor = Color.Transparent
        }
        左侧容器.Controls.Add(菜单容器)

        Dim 菜单项() = {"仪表盘", "用户管理", "角色权限", "系统设置", "操作日志"}
        For i = 0 To 菜单项.Length - 1
            Dim btn As New Button With {
                .Text = 菜单项(i),
                .Width = 184,
                .Height = 44,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = If(i = 1, Color.FromArgb(60, 120, 230), Color.FromArgb(42, 42, 42)),
                .ForeColor = Color.White,
                .Cursor = Cursors.Hand,
                .Margin = New Padding(0, 0, 0, 10)
            }
            btn.FlatAppearance.BorderSize = 0
            menuClickHandler(btn)
            菜单容器.Controls.Add(btn)
        Next

        Return 左侧容器
    End Function

    Private Sub menuClickHandler(btn As Button)
        AddHandler btn.Click, Sub()
                                  MessageBox.Show($"已切换到：{btn.Text}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                              End Sub
    End Sub

    Private Function 创建右侧内容区() As Control
        Dim 右侧容器 As New Panel With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16),
            .BackColor = Color.FromArgb(30, 30, 30)
        }

        Dim 主布局 As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .RowCount = 4,
            .ColumnCount = 1
        }
        主布局.RowStyles.Add(New RowStyle(SizeType.Absolute, 108))
        主布局.RowStyles.Add(New RowStyle(SizeType.Absolute, 74))
        主布局.RowStyles.Add(New RowStyle(SizeType.Percent, 68))
        主布局.RowStyles.Add(New RowStyle(SizeType.Percent, 32))
        右侧容器.Controls.Add(主布局)

        主布局.Controls.Add(创建统计卡片区(), 0, 0)
        主布局.Controls.Add(创建筛选区(), 0, 1)
        主布局.Controls.Add(创建数据表区(), 0, 2)
        主布局.Controls.Add(创建详情和操作区(), 0, 3)
        Return 右侧容器
    End Function

    Private Function 创建统计卡片区() As Control
        Dim 卡片容器 As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1
        }
        For i = 0 To 3
            卡片容器.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next

        指标标签1.Text = "总用户数" & vbCrLf & "12,846"
        指标标签2.Text = "在线用户" & vbCrLf & "592"
        指标标签3.Text = "今日新增" & vbCrLf & "178"
        指标标签4.Text = "待处理工单" & vbCrLf & "24"

        卡片容器.Controls.Add(创建指标卡(指标标签1, Color.FromArgb(60, 120, 230)), 0, 0)
        卡片容器.Controls.Add(创建指标卡(指标标签2, Color.FromArgb(42, 161, 152)), 1, 0)
        卡片容器.Controls.Add(创建指标卡(指标标签3, Color.FromArgb(224, 140, 56)), 2, 0)
        卡片容器.Controls.Add(创建指标卡(指标标签4, Color.FromArgb(187, 77, 131)), 3, 0)
        Return 卡片容器
    End Function

    Private Function 创建指标卡(label As Label, accent As Color) As Control
        Dim 卡片 As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(38, 38, 38),
            .Margin = New Padding(0, 0, 10, 0),
            .Padding = New Padding(12, 10, 12, 10)
        }

        Dim 颜色条 As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 4,
            .BackColor = accent
        }
        卡片.Controls.Add(颜色条)

        label.Dock = DockStyle.Fill
        label.Font = New Font("Microsoft YaHei UI", 12, FontStyle.Bold)
        label.TextAlign = ContentAlignment.MiddleLeft
        label.ForeColor = Color.WhiteSmoke
        label.Padding = New Padding(2, 8, 2, 0)
        卡片.Controls.Add(label)
        Return 卡片
    End Function

    Private Function 创建筛选区() As Control
        Dim 容器 As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(34, 34, 34),
            .Padding = New Padding(12, 14, 12, 10)
        }

        Dim 流布局 As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .AutoScroll = True
        }
        容器.Controls.Add(流布局)

        搜索输入框.Width = 220
        搜索输入框.Text = "输入用户名 / 邮箱 / 手机号"
        搜索输入框.ForeColor = Color.Gray
        AddHandler 搜索输入框.GotFocus, Sub()
                                        If 搜索输入框.ForeColor = Color.Gray Then
                                            搜索输入框.Text = ""
                                            搜索输入框.ForeColor = Color.Black
                                        End If
                                    End Sub
        AddHandler 搜索输入框.LostFocus, Sub()
                                         If String.IsNullOrWhiteSpace(搜索输入框.Text) Then
                                             搜索输入框.Text = "输入用户名 / 邮箱 / 手机号"
                                             搜索输入框.ForeColor = Color.Gray
                                         End If
                                     End Sub

        状态筛选框.Width = 120
        状态筛选框.DropDownStyle = ComboBoxStyle.DropDownList
        状态筛选框.Items.AddRange(New Object() {"全部状态", "正常", "禁用", "待审核"})
        状态筛选框.SelectedIndex = 0

        起始日期.Width = 132
        起始日期.Format = DateTimePickerFormat.Custom
        起始日期.CustomFormat = "yyyy-MM-dd"

        结束日期.Width = 132
        结束日期.Format = DateTimePickerFormat.Custom
        结束日期.CustomFormat = "yyyy-MM-dd"

        Dim 查询按钮 As New Button With {.Text = "查询", .Width = 78, .Height = 28}
        Dim 重置按钮 As New Button With {.Text = "重置", .Width = 78, .Height = 28}
        Dim 新增按钮 As New Button With {.Text = "新增用户", .Width = 96, .Height = 28}

        AddHandler 查询按钮.Click, AddressOf 查询按钮点击
        AddHandler 重置按钮.Click, AddressOf 重置按钮点击
        AddHandler 新增按钮.Click, Sub() MessageBox.Show("这里可以接新增用户流程", "提示")

        流布局.Controls.Add(创建字段标签("关键词"))
        流布局.Controls.Add(搜索输入框)
        流布局.Controls.Add(创建字段标签("状态"))
        流布局.Controls.Add(状态筛选框)
        流布局.Controls.Add(创建字段标签("时间范围"))
        流布局.Controls.Add(起始日期)
        流布局.Controls.Add(New Label With {.Text = "至", .Width = 26, .TextAlign = ContentAlignment.MiddleCenter, .ForeColor = Color.Silver, .Padding = New Padding(0, 5, 0, 0)})
        流布局.Controls.Add(结束日期)
        流布局.Controls.Add(查询按钮)
        流布局.Controls.Add(重置按钮)
        流布局.Controls.Add(新增按钮)
        Return 容器
    End Function

    Private Function 创建字段标签(text As String) As Label
        Return New Label With {
            .Text = text,
            .Width = 56,
            .ForeColor = Color.Silver,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(0, 5, 0, 0)
        }
    End Function

    Private Function 创建数据表区() As Control
        Dim 容器 As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(34, 34, 34),
            .Padding = New Padding(0, 10, 0, 10)
        }

        DataGrid.Dock = DockStyle.Fill
        DataGrid.AllowUserToAddRows = False
        DataGrid.AllowUserToDeleteRows = False
        DataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGrid.MultiSelect = False
        DataGrid.ReadOnly = True
        DataGrid.BackgroundColor = Color.FromArgb(28, 28, 28)
        DataGrid.BorderStyle = BorderStyle.None
        DataGrid.RowHeadersVisible = False
        DataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGrid.ColumnHeadersHeight = 36
        DataGrid.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30)
        DataGrid.DefaultCellStyle.ForeColor = Color.WhiteSmoke
        DataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 99, 221)
        DataGrid.DefaultCellStyle.SelectionForeColor = Color.White
        DataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45)
        DataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gainsboro
        DataGrid.EnableHeadersVisualStyles = False
        AddHandler DataGrid.SelectionChanged, AddressOf 表格选择变动

        DataGrid.Columns.Add("编号", "编号")
        DataGrid.Columns.Add("用户名", "用户名")
        DataGrid.Columns.Add("状态", "状态")
        DataGrid.Columns.Add("角色", "角色")
        DataGrid.Columns.Add("最近登录", "最近登录")
        DataGrid.Columns.Add("更新人", "更新人")

        容器.Controls.Add(DataGrid)
        Return 容器
    End Function

    Private Function 创建详情和操作区() As Control
        Dim 分割 As New SplitContainer With {
            .Dock = DockStyle.Fill,
            .SplitterDistance = 760,
            .BackColor = Color.FromArgb(34, 34, 34)
        }

        详情文本框.Dock = DockStyle.Fill
        详情文本框.ReadOnly = True
        详情文本框.BackColor = Color.FromArgb(28, 28, 28)
        详情文本框.ForeColor = Color.Gainsboro
        详情文本框.BorderStyle = BorderStyle.None
        详情文本框.Font = New Font("Consolas", 10)
        分割.Panel1.Padding = New Padding(12)
        分割.Panel1.Controls.Add(详情文本框)

        Dim 按钮区 As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .Padding = New Padding(12)
        }
        分割.Panel2.Controls.Add(按钮区)

        Dim 编辑按钮 As New Button With {.Text = "编辑", .Width = 140, .Height = 34}
        Dim 禁用按钮 As New Button With {.Text = "禁用", .Width = 140, .Height = 34}
        Dim 重置按钮 As New Button With {.Text = "重置密码", .Width = 140, .Height = 34}
        Dim 导出按钮 As New Button With {.Text = "导出报表", .Width = 140, .Height = 34}

        AddHandler 编辑按钮.Click, Sub() MessageBox.Show("这里可以接编辑用户逻辑", "提示")
        AddHandler 禁用按钮.Click, Sub() MessageBox.Show("这里可以接状态变更逻辑", "提示")
        AddHandler 重置按钮.Click, Sub() MessageBox.Show("这里可以接密码重置逻辑", "提示")
        AddHandler 导出按钮.Click, Sub() MessageBox.Show("这里可以接导出流程", "提示")

        按钮区.Controls.Add(编辑按钮)
        按钮区.Controls.Add(禁用按钮)
        按钮区.Controls.Add(重置按钮)
        按钮区.Controls.Add(导出按钮)
        Return 分割
    End Function

    Private Sub 初始化数据()
        Dim rows = {
            New String() {"U10001", "admin", "正常", "超级管理员", "2026-03-06 12:30", "system"},
            New String() {"U10027", "alice", "正常", "运营", "2026-03-06 09:10", "admin"},
            New String() {"U10058", "bob", "待审核", "客服", "2026-03-05 20:42", "alice"},
            New String() {"U10079", "charlie", "禁用", "审计", "2026-03-01 18:16", "admin"},
            New String() {"U10115", "dora", "正常", "财务", "2026-03-06 08:02", "bob"}
        }
        For Each row In rows
            DataGrid.Rows.Add(row)
        Next

        If DataGrid.Rows.Count > 0 Then
            DataGrid.Rows(0).Selected = True
            刷新详情()
        End If
    End Sub

    Private Sub 表格选择变动(sender As Object, e As EventArgs)
        刷新详情()
    End Sub

    Private Sub 刷新详情()
        If DataGrid.SelectedRows.Count = 0 Then
            详情文本框.Text = "未选择任何记录。"
            Return
        End If

        Dim r = DataGrid.SelectedRows(0)
        详情文本框.Text =
$"【用户详情】{vbCrLf}" &
$"编号: {r.Cells(0).Value}{vbCrLf}" &
$"用户名: {r.Cells(1).Value}{vbCrLf}" &
$"状态: {r.Cells(2).Value}{vbCrLf}" &
$"角色: {r.Cells(3).Value}{vbCrLf}" &
$"最近登录: {r.Cells(4).Value}{vbCrLf}" &
$"更新人: {r.Cells(5).Value}{vbCrLf}{vbCrLf}" &
$"备注: 这里可以展示扩展信息，如登录 IP、权限组、风控标记等。"
    End Sub

    Private Sub 查询按钮点击(sender As Object, e As EventArgs)
        MessageBox.Show($"模拟查询：关键词={搜索输入框.Text}，状态={状态筛选框.Text}，时间={起始日期.Text} 至 {结束日期.Text}", "查询")
    End Sub

    Private Sub 重置按钮点击(sender As Object, e As EventArgs)
        搜索输入框.Text = "输入用户名 / 邮箱 / 手机号"
        搜索输入框.ForeColor = Color.Gray
        状态筛选框.SelectedIndex = 0
        起始日期.Value = Date.Today
        结束日期.Value = Date.Today
    End Sub
End Class
