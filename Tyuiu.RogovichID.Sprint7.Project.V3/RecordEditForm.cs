using Tyuiu.RogovichID.Sprint7.Project.V3.Lib;

namespace Tyuiu.RogovichID.Sprint7.Project.V3;

internal class RecordEditForm : Form
{
    private readonly string category_RID;
    private readonly RecordData original_RID;
    private readonly Dictionary<string, TextBox> inputs_RID = new();
    public RecordData Record_RID { get; private set; }
    public RecordEditForm() : this("Аудитория", new RecordData { Category = "Аудитория" }) { }

    public RecordEditForm(string category) : this(category, new RecordData { Category = category }) { }
    public RecordEditForm(RecordData record) : this(record.Category, record) { }
    private RecordEditForm(string category, RecordData record)
    {
        category_RID = category; original_RID = record;
        Record_RID = new RecordData { Id=record.Id, Category=record.Category, Code=record.Code, Name=record.Name, FullName=record.FullName,
            Address=record.Address, Position=record.Position, Hours=record.Hours, ControlType=record.ControlType, Section=record.Section,
            Head=record.Head, RoomNumber=record.RoomNumber, Subject=record.Subject, Teacher=record.Teacher };
        Text = record.Id == 0 ? $"Добавление: {category}" : $"Изменение: {category}";
        StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; Width = 520; AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Font = new Font("Segoe UI", 9);
        var layout = new TableLayoutPanel { Dock=DockStyle.Fill, AutoSize=true, Padding=new Padding(18), ColumnCount=2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310));
        Controls.Add(layout);
        foreach (var field in FieldsFor_RID(category))
        {
            var label = new Label { Text=field.Caption, AutoSize=true, Anchor=AnchorStyles.Left, Margin=new Padding(3,9,3,7) };
            var box = new TextBox { Width=295, Text=field.Getter(Record_RID), Margin=new Padding(3,4,3,4) };
            inputs_RID[field.Key] = box;
            layout.Controls.Add(label); layout.Controls.Add(box);
        }
        var buttons = new FlowLayoutPanel { AutoSize=true, FlowDirection=FlowDirection.RightToLeft, Dock=DockStyle.Fill, Padding=new Padding(0,10,0,0) };
        var ok = new Button { Text="Сохранить", DialogResult=DialogResult.OK, AutoSize=true };
        var cancel = new Button { Text="Отмена", DialogResult=DialogResult.Cancel, AutoSize=true };
        ok.Click += (_,_) => { if (!Apply_RID()) DialogResult=DialogResult.None; };
        buttons.Controls.Add(cancel); buttons.Controls.Add(ok);
        layout.Controls.Add(new Label()); layout.Controls.Add(buttons);
        AcceptButton=ok; CancelButton=cancel;
    }

    private bool Apply_RID()
    {
        foreach (var pair in inputs_RID)
        {
            string v = pair.Value.Text.Trim();
            switch (pair.Key)
            {
                case "Code": Record_RID.Code=v; break; case "Name": Record_RID.Name=v; break;
                case "FullName": Record_RID.FullName=v; break; case "Address": Record_RID.Address=v; break;
                case "Position": Record_RID.Position=v; break; case "Hours":
                    if (!int.TryParse(v, out int h) || h < 0) { MessageBox.Show("Количество часов должно быть целым неотрицательным числом."); return false; }
                    Record_RID.Hours=h; break;
                case "ControlType": Record_RID.ControlType=v; break; case "Section": Record_RID.Section=v; break;
                case "Head": Record_RID.Head=v; break; case "RoomNumber": Record_RID.RoomNumber=v; break;
                case "Subject": Record_RID.Subject=v; break; case "Teacher": Record_RID.Teacher=v; break;
            }
        }
        string required = category_RID == "Преподаватель" ? Record_RID.FullName :
            category_RID == "Аудитория" ? Record_RID.RoomNumber : Record_RID.Name;
        if (string.IsNullOrWhiteSpace(required)) { MessageBox.Show("Заполните основное поле записи."); return false; }
        return true;
    }

    private static List<(string Key,string Caption,Func<RecordData,string> Getter)> FieldsFor_RID(string category)
    {
        var all = new Dictionary<string,List<(string,string,Func<RecordData,string>)>>
        {
            ["Преподаватель"] = new() { ("FullName","ФИО",r=>r.FullName), ("Address","Город",r=>r.Address), ("Position","Должность",r=>r.Position) },
            ["Предмет"] = new() { ("Code","Код предмета",r=>r.Code), ("Name","Название",r=>r.Name), ("Hours","Количество часов",r=>r.Hours.ToString()), ("ControlType","Форма контроля",r=>r.ControlType), ("Section","Направление",r=>r.Section) },
            ["Кафедра"] = new() { ("Code","Код кафедры",r=>r.Code), ("Name","Название кафедры",r=>r.Name), ("Head","Заведующий",r=>r.Head) },
            ["Аудитория"] = new() { ("RoomNumber","Номер аудитории",r=>r.RoomNumber), ("Subject","Предмет",r=>r.Subject), ("Teacher","Преподаватель",r=>r.Teacher) }
        };
        return all[category].Select(x=>(x.Item1,x.Item2,x.Item3)).ToList();
    }
}

internal sealed class FormGuide : Form
{
    public FormGuide()
    {
        Text="Руководство пользователя"; StartPosition=FormStartPosition.CenterParent; Size=new Size(650,430);
        var content=new RichTextBox { Dock=DockStyle.Fill, ReadOnly=true, BackColor=Color.White, BorderStyle=BorderStyle.None, Font=new Font("Segoe UI",10), Padding=new Padding(15), Text=
@"РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ

1. Выберите нужный раздел: «Преподаватели», «Предметы», «Кафедры» или «Аудитории».
2. Для поиска введите часть названия, ФИО, кода или другого значения в поле поиска этого раздела.
3. Выберите порядок сортировки: без сортировки, от А до Я или от Я до А.
4. Нажмите «Добавить», чтобы создать запись.
5. Для изменения выделите строку и нажмите «Изменить» либо дважды щёлкните по строке.
6. Для удаления выделите строку и нажмите «Удалить».
7. В меню «Файл» можно открыть CSV-файл или сохранить данные в другой файл.

Изменения автоматически сохраняются в текущий CSV-файл." };
        Controls.Add(content);
    }
}
internal sealed class FormAbout : Form
{
    public FormAbout()
    {
        Text="О программе"; StartPosition=FormStartPosition.CenterParent; FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false; MinimizeBox=false; Size=new Size(430,220);
        var label=new Label { Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter, Font=new Font("Segoe UI",10),
            Text="Информационная система университета\n\nстудент Рогович И.Д.\n\nИБКСб-26-1\nСпринт7" };
        Controls.Add(label);
    }
}
