namespace Tyuiu.RogovichID.Sprint7.Project.V3;

partial class FormMain
{
    private System.ComponentModel.IContainer? components = null;
    private MenuStrip menuMain_RID = null!;
    private ToolStripMenuItem menuFile_RID = null!, menuOpen_RID = null!, menuSave_RID = null!, menuExit_RID = null!, menuHelp_RID = null!, menuGuide_RID = null!, menuAbout_RID = null!;
    private TabControl tabsMain_RID = null!;
    private TabPage tabHome_RID = null!;
    private StatusStrip statusMain_RID = null!;
    private ToolStripStatusLabel statusLabel_RID = null!;
    private Panel chartPanel_RID = null!;
    private Label valueTotal_RID = null!, valueTeachers_RID = null!, valueSubjects_RID = null!, valueDepartments_RID = null!, valueRooms_RID = null!, valueHours_RID = null!, valueAverage_RID = null!;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

    private TableLayoutPanel homeLayout_RID = null!;
    private TableLayoutPanel cards_RID = null!;
    private GroupBox chartGroup_RID = null!;
    private Label heading_RID = null!;
    private Panel[] cardPanels_RID = null!;
    private Label[] cardTitles_RID = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        Text = "Информационная система университета";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 700);
        Size = new Size(1250, 820);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(246, 248, 251);

        menuMain_RID = new MenuStrip();
        menuFile_RID = new ToolStripMenuItem("Файл");
        menuOpen_RID = new ToolStripMenuItem("Открыть CSV", null, menuOpen_RID_Click);
        menuSave_RID = new ToolStripMenuItem("Сохранить как", null, menuSave_RID_Click);
        menuExit_RID = new ToolStripMenuItem("Выход", null, menuExit_RID_Click);
        menuFile_RID.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_RID, menuSave_RID, new ToolStripSeparator(), menuExit_RID });
        menuHelp_RID = new ToolStripMenuItem("Справка");
        menuGuide_RID = new ToolStripMenuItem("Руководство пользователя", null, menuGuide_RID_Click);
        menuAbout_RID = new ToolStripMenuItem("О программе", null, menuAbout_RID_Click);
        menuHelp_RID.DropDownItems.AddRange(new ToolStripItem[] { menuGuide_RID, menuAbout_RID });
        menuMain_RID.Items.AddRange(new ToolStripItem[] { menuFile_RID, menuHelp_RID });
        MainMenuStrip = menuMain_RID;

        tabsMain_RID = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Padding = new Point(14, 7) };
        tabHome_RID = new TabPage("Главная") { BackColor = Color.FromArgb(246, 248, 251), Padding = new Padding(18) };
        homeLayout_RID = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent };
        homeLayout_RID.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        homeLayout_RID.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        homeLayout_RID.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        heading_RID = new Label { Text = "Обзор университета", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 19F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 55, 75), TextAlign = ContentAlignment.MiddleLeft };
        cards_RID = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, Padding = new Padding(0, 4, 0, 8), BackColor = Color.Transparent };
        cards_RID.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        cards_RID.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        cardPanels_RID = new Panel[7];
        cardTitles_RID = new Label[7];
        Label[] values = new Label[7];
        string[] titles = { "Всего записей", "Преподаватели", "Предметы", "Кафедры", "Аудитории", "Всего часов", "Среднее часов" };
        for (int i = 0; i < 7; i++)
        {
            cardPanels_RID[i] = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = Color.White, Padding = new Padding(10, 5, 10, 5), MinimumSize = new Size(120, 78) };
            cardTitles_RID[i] = new Label { Text = titles[i], Dock = DockStyle.Top, Height = 27, ForeColor = Color.FromArgb(95, 105, 115), Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleLeft };
            values[i] = new Label { Text = "0", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.FromArgb(40, 85, 125), TextAlign = ContentAlignment.MiddleLeft, AutoSize = false, MinimumSize = new Size(40, 36) };
            cardPanels_RID[i].Controls.Add(values[i]);
            cardPanels_RID[i].Controls.Add(cardTitles_RID[i]);
            cards_RID.Controls.Add(cardPanels_RID[i], i % 4, i / 4);
        }
        valueTotal_RID = values[0];
        valueTeachers_RID = values[1];
        valueSubjects_RID = values[2];
        valueDepartments_RID = values[3];
        valueRooms_RID = values[4];
        valueHours_RID = values[5];
        valueAverage_RID = values[6];
        chartGroup_RID = new GroupBox { Text = "Количество записей по разделам", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Padding = new Padding(12) };
        chartPanel_RID = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, MinimumSize = new Size(400, 250) };
        chartPanel_RID.Paint += chartPanel_RID_Paint;
        chartGroup_RID.Controls.Add(chartPanel_RID);
        homeLayout_RID.Controls.Add(heading_RID, 0, 0);
        homeLayout_RID.Controls.Add(cards_RID, 0, 1);
        homeLayout_RID.Controls.Add(chartGroup_RID, 0, 2);
        tabHome_RID.Controls.Add(homeLayout_RID);
        tabsMain_RID.TabPages.Add(tabHome_RID);

        statusMain_RID = new StatusStrip();
        statusLabel_RID = new ToolStripStatusLabel("Готово") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        statusMain_RID.Items.Add(statusLabel_RID);
        Controls.Add(tabsMain_RID);
        Controls.Add(statusMain_RID);
        Controls.Add(menuMain_RID);
    }

}
