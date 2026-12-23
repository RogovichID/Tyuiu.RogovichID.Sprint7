using Tyuiu.RogovichID.Sprint7.Project.V3.Lib;

namespace Tyuiu.RogovichID.Sprint7.Project.V3;

public partial class FormMain : Form
{
    private readonly DataService service_RID = new();
    private List<RecordData> records_RID = new();
    private string filePath_RID = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "university.csv");
    private readonly Dictionary<string, SectionControls_RID> sections_RID = new();

    public FormMain()
    {
        InitializeComponent();
        ConfigureDashboardColumns();
        BuildSections_RID();
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            return;
        LoadData_RID();
        RefreshAll_RID();
    }

    private void LoadData_RID()
    {
        try
        {
            if (File.Exists(filePath_RID)) records_RID = service_RID.LoadFromCsv(filePath_RID);
            else { records_RID = CreateDemoData_RID(); SaveData_RID(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить данные:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            records_RID = CreateDemoData_RID();
        }
    }

    private static List<RecordData> CreateDemoData_RID() => new()
    {
        new() { Id=1, Category="Преподаватель", FullName="Иванов Иван Иванович", Address="Тюмень", Position="Доцент" },
        new() { Id=2, Category="Преподаватель", FullName="Петрова Анна Сергеевна", Address="Тюмень", Position="Старший преподаватель" },
        new() { Id=3, Category="Предмет", Code="INF101", Name="Информатика", Hours=72, ControlType="Экзамен", Section="ИТ" },
        new() { Id=4, Category="Предмет", Code="MAT102", Name="Математика", Hours=54, ControlType="Зачёт", Section="Общие дисциплины" },
        new() { Id=5, Category="Кафедра", Code="K01", Name="Информационные системы", Head="Иванов Иван Иванович" },
        new() { Id=6, Category="Аудитория", RoomNumber="305", Teacher="Иванов И.И.", Subject="Информатика" }
    };

    private void SaveData_RID()
    {
        service_RID.SaveToCsv(records_RID, filePath_RID);
        statusLabel_RID.Text = $"Всего записей: {records_RID.Count} | Файл: {Path.GetFileName(filePath_RID)}";
    }

    private void BuildSections_RID()
    {
        AddSection_RID("Преподаватель", "Преподаватели", "ФИО");
        AddSection_RID("Предмет", "Предметы", "Название");
        AddSection_RID("Кафедра", "Кафедры", "Название");
        AddSection_RID("Аудитория", "Аудитории", "Номер / привязка");
    }

    private void AddSection_RID(string category, string tabName, string searchHint)
    {
        TabPage page = new(tabName) { Tag = category, Padding = new Padding(10) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 8, 0, 4), BackColor = Color.White };
        var searchLabel = new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(3, 10, 3, 0) };
        var search = new TextBox { Width = 230, PlaceholderText = "Введите текст для поиска", Margin = new Padding(3, 5, 12, 3) };
        var add = MakeButton_RID("Добавить");
        var edit = MakeButton_RID("Изменить");
        var delete = MakeButton_RID("Удалить");
        var sortLabel = new Label { Text = "Сортировка:", AutoSize = true, Margin = new Padding(12, 10, 3, 0) };
        var sort = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190, Margin = new Padding(3, 5, 3, 3) };
        var sortOptions = new List<object> { "Без сортировки", "От А до Я", "От Я до А", "По ID: по возрастанию", "По ID: по убыванию" };
        if (category == "Предмет")
        {
            sortOptions.Add("По часам: по возрастанию");
            sortOptions.Add("По часам: по убыванию");
        }
        sort.Items.AddRange(sortOptions.ToArray());
        sort.SelectedIndex = 0;
        var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, RowHeadersVisible = false,
            AllowUserToResizeRows = false, EditMode = DataGridViewEditMode.EditProgrammatically };
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 246);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        grid.RowTemplate.Height = 30;
        ConfigureColumns_RID(grid, category);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 225, 245);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 35, 45);
        grid.MouseDown += (_, e) =>
        {
            if (grid.HitTest(e.X, e.Y).Type != DataGridViewHitTestType.Cell) grid.ClearSelection();
        };
        page.MouseDown += (_, _) => grid.ClearSelection();
        toolbar.MouseDown += (_, _) => grid.ClearSelection();
        toolbar.Controls.AddRange(new Control[] { searchLabel, search, add, edit, delete, sortLabel, sort });
        layout.Controls.Add(toolbar, 0, 0); layout.Controls.Add(grid, 0, 1); page.Controls.Add(layout);
        tabsMain_RID.TabPages.Add(page);
        sections_RID[category] = new SectionControls_RID(search, sort, grid);
        search.TextChanged += (_, _) => BindSection_RID(category);
        sort.SelectedIndexChanged += (_, _) => BindSection_RID(category);
        add.Click += (_, _) => AddRecord_RID(category);
        edit.Click += (_, _) => EditRecord_RID(category);
        delete.Click += (_, _) => DeleteRecord_RID(category);
        grid.CellDoubleClick += (_, _) => EditRecord_RID(category);
    }

    private static Button MakeButton_RID(string text) => new()
    {
        Text = text, AutoSize = true, Height = 32, FlatStyle = FlatStyle.System,
        Margin = new Padding(3, 3, 3, 3), Padding = new Padding(8, 0, 8, 0)
    };

    private void RefreshAll_RID()
    {
        foreach (string category in sections_RID.Keys) BindSection_RID(category);
        UpdateDashboard_RID();
        statusLabel_RID.Text = $"Всего записей: {records_RID.Count} | Файл: {Path.GetFileName(filePath_RID)}";
    }

    private void BindSection_RID(string category)
    {
        if (!sections_RID.TryGetValue(category, out var controls)) return;
        IEnumerable<RecordData> view = records_RID.Where(r => r.Category == category);
        string query = controls.Search.Text.Trim();
        if (query.Length > 0) view = service_RID.Search(view, query);
        string sort = controls.Sort.SelectedItem?.ToString() ?? "Без сортировки";
        view = sort switch
        {
            "От А до Я" => view.OrderBy(GetSortName_RID, StringComparer.CurrentCultureIgnoreCase),
            "От Я до А" => view.OrderByDescending(GetSortName_RID, StringComparer.CurrentCultureIgnoreCase),
            "По ID: по возрастанию" => view.OrderBy(r => r.Id),
            "По ID: по убыванию" => view.OrderByDescending(r => r.Id),
            "По часам: по возрастанию" => view.OrderBy(r => r.Hours),
            "По часам: по убыванию" => view.OrderByDescending(r => r.Hours),
            _ => view
        };
        controls.Grid.DataSource = null;
        controls.Grid.DataSource = view.ToList();
        controls.Grid.ClearSelection();
    }

    private static string GetSortName_RID(RecordData r) =>
        !string.IsNullOrWhiteSpace(r.FullName) ? r.FullName :
        !string.IsNullOrWhiteSpace(r.Name) ? r.Name :
        !string.IsNullOrWhiteSpace(r.RoomNumber) ? r.RoomNumber : r.Code;

    private static void ConfigureColumns_RID(DataGridView grid, string category)
    {
        grid.Columns.Clear();
        AddColumn_RID(grid, "Id", "ID", 48, false);
        switch (category)
        {
            case "Преподаватель":
                AddColumn_RID(grid, "FullName", "ФИО", 190);
                AddColumn_RID(grid, "Address", "Город", 125);
                AddColumn_RID(grid, "Position", "Должность", 150);
                break;
            case "Предмет":
                AddColumn_RID(grid, "Code", "Код предмета", 90, false);
                AddColumn_RID(grid, "Name", "Название", 180);
                AddColumn_RID(grid, "Hours", "Часы", 65);
                AddColumn_RID(grid, "ControlType", "Форма контроля", 115);
                AddColumn_RID(grid, "Section", "Направление", 150);
                break;
            case "Кафедра":
                AddColumn_RID(grid, "Code", "Код кафедры", 78, false);
                AddColumn_RID(grid, "Name", "Название кафедры", 220);
                AddColumn_RID(grid, "Head", "Заведующий", 190);
                break;
            case "Аудитория":
                AddColumn_RID(grid, "RoomNumber", "Номер аудитории", 130);
                AddColumn_RID(grid, "Subject", "Предмет", 180);
                AddColumn_RID(grid, "Teacher", "Преподаватель", 190);
                break;
        }
    }

    private static void AddColumn_RID(DataGridView grid, string property, string caption, int width, bool fill = true)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = property, DataPropertyName = property, HeaderText = caption,
            MinimumWidth = property == "Id" ? 42 : 55, Width = width,
            AutoSizeMode = fill ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void UpdateDashboard_RID()
    {
        StatisticsData s = service_RID.GetStatistics(records_RID);
        valueTotal_RID.Text = s.TotalRecords.ToString();
        valueTeachers_RID.Text = s.Teachers.ToString();
        valueSubjects_RID.Text = s.Subjects.ToString();
        valueDepartments_RID.Text = s.Departments.ToString();
        valueRooms_RID.Text = s.Classrooms.ToString();
        valueHours_RID.Text = s.TotalHours.ToString();
        valueAverage_RID.Text = s.AverageHours.ToString("0.###");
        chartPanel_RID.Invalidate();
    }

    private void chartPanel_RID_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        var categories = new[] { "Аудитория", "Кафедра", "Предмет", "Преподаватель" };
        var counts = service_RID.GetCategoryCounts(records_RID);
        int max = Math.Max(1, categories.Select(c => counts.GetValueOrDefault(c)).DefaultIfEmpty(0).Max());
        int left = 55, bottom = chartPanel_RID.Height - 42, top = 25;
        int available = Math.Max(20, bottom - top);
        int slot = Math.Max(70, (chartPanel_RID.Width - left - 25) / categories.Length);
        using var font = new Font("Segoe UI", 9);
        using var valueFont = new Font("Segoe UI", 10, FontStyle.Bold);
        using var axis = new Pen(Color.LightGray);
        using var bar = new SolidBrush(Color.FromArgb(55, 119, 170));
        using var text = new SolidBrush(Color.FromArgb(45, 55, 65));
        e.Graphics.DrawLine(axis, left, top, left, bottom);
        e.Graphics.DrawLine(axis, left, bottom, chartPanel_RID.Width - 15, bottom);
        for (int i = 0; i < categories.Length; i++)
        {
            int value = counts.GetValueOrDefault(categories[i]);
            int h = value == 0 ? 0 : Math.Max(3, (int)(available * value / (double)max));
            int x = left + i * slot + 15;
            int w = Math.Min(90, slot - 28);
            if (h > 0) e.Graphics.FillRectangle(bar, x, bottom - h, w, h);
            e.Graphics.DrawString(value.ToString(), valueFont, text, x + w / 2f - 6, Math.Max(top, bottom - h - 24));
            e.Graphics.DrawString(categories[i], font, text, x - 8, bottom + 8);
        }
    }

    private void AddRecord_RID(string category)
    {
        using var dialog = CreateEditForm_RID(category);
        if (dialog.ShowDialog(this) == DialogResult.OK) { service_RID.AddRecord(records_RID, dialog.Record_RID); SaveData_RID(); RefreshAll_RID(); }
    }
    private void EditRecord_RID(string category)
    {
        var grid = sections_RID[category].Grid;
        var selected = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as RecordData : null;
        if (selected == null) { MessageBox.Show("Сначала выберите запись в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        using var dialog = CreateEditForm_RID(selected);
        if (dialog.ShowDialog(this) == DialogResult.OK) { service_RID.UpdateRecord(records_RID, dialog.Record_RID); SaveData_RID(); RefreshAll_RID(); }
    }
    private void DeleteRecord_RID(string category)
    {
        var grid = sections_RID[category].Grid;
        var selected = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as RecordData : null;
        if (selected == null) { MessageBox.Show("Сначала выберите запись в таблице.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show($"Удалить запись «{GetSortName_RID(selected)}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        { service_RID.DeleteRecord(records_RID, selected.Id); SaveData_RID(); RefreshAll_RID(); }
    }


    private static RecordEditForm CreateEditForm_RID(string category) => category switch
    {
        "Преподаватель" => new FormTeacherEdit(),
        "Предмет" => new FormSubjectEdit(),
        "Кафедра" => new FormDepartmentEdit(),
        "Аудитория" => new FormClassroomEdit(),
        _ => throw new ArgumentException("Неизвестный раздел.")
    };

    private static RecordEditForm CreateEditForm_RID(RecordData record) => record.Category switch
    {
        "Преподаватель" => new FormTeacherEdit(record),
        "Предмет" => new FormSubjectEdit(record),
        "Кафедра" => new FormDepartmentEdit(record),
        "Аудитория" => new FormClassroomEdit(record),
        _ => throw new ArgumentException("Неизвестный раздел.")
    };

    private void OpenFile_RID()
    {
        using var dialog = new OpenFileDialog { Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try { records_RID = service_RID.LoadFromCsv(dialog.FileName); filePath_RID = dialog.FileName; RefreshAll_RID(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
    private void ConfigureDashboardColumns()
    {
        cards_RID.ColumnStyles.Clear();

        cards_RID.ColumnCount = 4;

        for (int i = 0; i < 4; i++)
        {
            cards_RID.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));
        }
    }
    private void SaveAs_RID()
    {
        using var dialog = new SaveFileDialog { Filter = "Файлы CSV (*.csv)|*.csv", FileName = "university.csv" };
        if (dialog.ShowDialog(this) == DialogResult.OK) { filePath_RID = dialog.FileName; SaveData_RID(); MessageBox.Show("Файл сохранён.", "Готово"); }
    }
    private void ShowGuide_RID() { using var f = new FormGuide(); f.ShowDialog(this); }
    private void ShowAbout_RID() { using var f = new FormAbout(); f.ShowDialog(this); }
    private void menuOpen_RID_Click(object? s, EventArgs e) => OpenFile_RID();
    private void menuSave_RID_Click(object? s, EventArgs e) => SaveAs_RID();
    private void menuExit_RID_Click(object? s, EventArgs e) => Close();
    private void menuGuide_RID_Click(object? s, EventArgs e) => ShowGuide_RID();
    private void menuAbout_RID_Click(object? s, EventArgs e) => ShowAbout_RID();

    private sealed record SectionControls_RID(TextBox Search, ComboBox Sort, DataGridView Grid);
}
