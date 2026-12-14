using System.Globalization;
using Microsoft.AspNetCore.Components;
using Quro.Grid.Data;
using Quro.Grid.Definition;

namespace Quro.Grid;

/// <summary>
/// 컬럼 정의 (Spec 4.5). 직접 그리지 않고 부모 <see cref="QuroGrid{TItem}"/>에 등록만 한다.
/// </summary>
public sealed class QuroColumn : ComponentBase, IDisposable
{
    [CascadingParameter] internal IColumnHost? Host { get; set; }

    /// <summary>이 컬럼을 묶은 다단 헤더 그룹 (GS-070). 없으면 null</summary>
    [CascadingParameter] internal QuroColumnGroup? Group { get; set; }

    /// <summary>Property name of the row item bound to this column.</summary>
    [Parameter, EditorRequired] public string Field { get; set; } = "";

    /// <summary>헤더 리소스 키 (Spec 4.8). 문자열을 하드코딩하지 않는다.</summary>
    [Parameter, EditorRequired] public string HeaderKey { get; set; } = "";

    /// <summary>Cell type (Spec 4.6).</summary>
    [Parameter] public CellType Type { get; set; } = CellType.Text;

    /// <summary>.NET 서식 문자열 (예: N3). 표시는 그리드의 Culture를 따른다.</summary>
    [Parameter] public string? Format { get; set; }

    /// <summary>True when the cells cannot be edited.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Editable only on added rows (state Inserted); read-only on saved rows. Screen definition <c>edit: new</c>, G-01.</summary>
    [Parameter] public bool NewRowOnly { get; set; }

    /// <summary>Header filter allowed (G-04). Default true.</summary>
    [Parameter] public bool Filterable { get; set; } = true;

    /// <summary>Header sort allowed (G-04). Default true.</summary>
    [Parameter] public bool Sortable { get; set; } = true;

    /// <summary>Grouping by this column allowed (G-04). Default true.</summary>
    [Parameter] public bool Groupable { get; set; } = true;

    /// <summary>
    /// Text alignment of the body and footer cells (GS-102). Null is the default for the type: Number, Currency and fields of a
    /// numeric type are right, Check, Combo, Button and Image are centered, the rest left. Headers are not affected.
    /// </summary>
    [Parameter] public ColumnAlign? Align { get; set; }

    /// <summary>
    /// Vertical alignment of the body, footer and subtotal cells and an open editor (A-77). Null keeps them at the top. Rows are only as
    /// tall as their content unless the grid is paged (<see cref="QuroGrid{TItem}.RowHeight"/>), so it shows only in a taller row.
    /// Headers are not affected.
    /// </summary>
    [Parameter] public ColumnVAlign? VAlign { get; set; }

    /// <summary>
    /// Draws a value equal to the one above as blank, with no line between them (A-78). Display only: each cell keeps its value for
    /// editing, selection, copy and screen readers. The active cell, a selected range and an open editor show the value. Compares the
    /// shown text and never merges blanks. A run ends at a change in a merged column to the left, a deleted row, a marked cell and a
    /// group head or subtotal. No effect on Check, Button and Image columns, or on paged and tree grids.
    /// </summary>
    [Parameter] public bool MergeRepeated { get; set; }

    /// <summary>열 너비 (px).</summary>
    [Parameter] public int Width { get; set; } = 120;

    /// <summary>Footer and group subtotal aggregate. On a paged grid only Sum shows a value, from the server total (A-76).</summary>
    [Parameter] public Aggregate Aggregate { get; set; }

    /// <summary>Currency 컬럼에서 행의 통화 코드를 읽을 필드 (Spec 4.6).</summary>
    [Parameter] public string? CurrencyField { get; set; }

    /// <summary>필수 입력 (DataSet 규칙으로 등록, Addendum A-10).</summary>
    [Parameter] public bool Required { get; set; }

    /// <summary>Smallest allowed number (registered as a data set rule).</summary>
    [Parameter] public decimal? Min { get; set; }
    /// <summary>Largest allowed number (registered as a data set rule).</summary>
    [Parameter] public decimal? Max { get; set; }

    /// <summary>
    /// Popup 셀 코드 조회 (Addendum A-16). 입력 문자열 → 일치하는 코드 목록.
    /// 1건이면 자동 확정, 여러 건이면 OnPopupRequested, 0건이면 편집 유지 (A-05).
    /// </summary>
    [Parameter] public Func<string, Task<IReadOnlyList<string>>>? Lookup { get; set; }

    /// <summary>Combo 셀 목록 (Spec 4.6: 공통코드).</summary>
    [Parameter] public IReadOnlyList<ComboOption>? Options { get; set; }

    /// <summary>
    /// Combo list from a code data set (A-57), in place of <see cref="Options"/>: <see cref="ValueField"/> is stored,
    /// <see cref="TextField"/> is shown. Deleted code rows are left out. The grid redraws when the code data set changes.
    /// </summary>
    [Parameter] public IQuroDataSet? OptionsSource { get; set; }

    /// <summary>Field of <see cref="OptionsSource"/> that holds the code (the stored value).</summary>
    [Parameter] public string? ValueField { get; set; }

    /// <summary>
    /// Field of <see cref="OptionsSource"/> that holds the shown text. On a <see cref="CellType.Image"/> column: the
    /// grid row field that holds the alt text (A-56); without it the alt text is empty.
    /// </summary>
    [Parameter] public string? TextField { get; set; }

    /// <summary>Linked combo: field of <see cref="OptionsSource"/> holding each code's parent value. Set with <see cref="ParentField"/>.</summary>
    [Parameter] public string? FilterField { get; set; }

    /// <summary>
    /// Linked combo: grid row field holding the parent value. Only codes whose <see cref="FilterField"/> equals it are
    /// listed (none while it is null). When it changes and the code left the list, the cell is cleared.
    /// </summary>
    [Parameter] public string? ParentField { get; set; }

    /// <summary>Check 셀에서 체크 상태로 저장할 값 (Y/N 매핑 등). 기본 true.</summary>
    [Parameter] public object? CheckedValue { get; set; } = true;

    /// <summary>Check 셀에서 체크 해제 상태로 저장할 값. 기본 false.</summary>
    [Parameter] public object? UncheckedValue { get; set; } = false;

    /// <summary>Button 셀 표시 문자열 리소스 키 (Spec 4.8). Button 컬럼의 Field는 식별자일 뿐 값을 읽지 않는다.</summary>
    [Parameter] public string? TextKey { get; set; }

    /// <summary>
    /// Whether a <see cref="CellType.Button"/> cell works on a row (A-85; argument = row item). When it returns false the cell is
    /// aria-disabled and dimmed, and a click, Enter or Space raises no OnCellButtonClick. Null enables every row. Asked when the
    /// row is drawn, so it follows the row's values. Button columns only.
    /// </summary>
    [Parameter] public Func<object, bool>? ButtonEnabled { get; set; }

    /// <summary>
    /// Display-only value from the row item (A-59). The grid doesn't evaluate expressions; the app gives the function.
    /// The column is read-only and not saved, and <see cref="Field"/> is only an identifier. Header filter, sort,
    /// grouping and export are off; the footer Sum adds the computed values.
    /// </summary>
    [Parameter] public Func<object, object?>? Compute { get; set; }

    /// <summary>Cell look by row item and cell value (the computed value on a <see cref="Compute"/> column), A-59.</summary>
    [Parameter] public Func<object, object?, CellTone>? CellStyle { get; set; }

    /// <summary>
    /// Input mask of a <see cref="CellType.Mask"/> column (A-56), same grammar as QuroMaskBox: <c>0</c> digit,
    /// <c>A</c> letter, <c>*</c> letter or digit, <c>\</c> makes the next character fixed, anything else is fixed.
    /// String columns only.
    /// </summary>
    [Parameter] public string? Mask { get; set; }

    /// <summary>Parsed <see cref="Mask"/>; null when the column is not a Mask cell.</summary>
    internal QuroMask? ParsedMask { get; private set; }

    /// <summary>
    /// Address of a <see cref="CellType.Link"/> column (A-81), e.g. <c>/orders/{orderNo}</c>. Each
    /// <c>{field}</c> is replaced by that field of the row, URL-encoded. When a placeholder value is empty, or the row
    /// is marked deleted, the cell shows its text without a link. Required on a Link column, not allowed on others.
    /// </summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Parsed <see cref="Href"/>: literal text, or a field name when <c>IsField</c>. Null when the column is not a Link cell.</summary>
    internal IReadOnlyList<(string Text, bool IsField)>? HrefParts { get; private set; }

    private object? _rendered;
    private IQuroDataSet? _codes;   // OptionsSource whose events this column follows
    private Dictionary<string, List<ComboOption>>? _lists;   // code lists by parent key (AllCodes = no filter), dropped on any code change

    private const string AllCodes = "\0";

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Host is null)
            throw new InvalidOperationException($"{nameof(QuroColumn)}은 QuroGrid 안에서만 쓸 수 있습니다.");
        CheckCodeSource();
        CheckMask();
        CheckHref();
        CheckButtonEnabled();
        BindCodes(OptionsSource);
        Host.AddColumn(this);
    }

    /// <summary>정의가 실제로 바뀐 경우에만 그리드 전체를 다시 그리게 한다 (R4).</summary>
    protected override void OnParametersSet()
    {
        object now = (Field, HeaderKey, Type, Format, ReadOnly, Width, Aggregate, CurrencyField, Required, Min, Max,
            (Lookup, Options, CheckedValue, UncheckedValue, TextKey), (NewRowOnly, Filterable, Sortable, Groupable),
            (Compute, CellStyle, Align, VAlign, MergeRepeated), (OptionsSource, ValueField, TextField, FilterField, ParentField), (Mask, Href, ButtonEnabled));
        if (_rendered is not null && !Equals(now, _rendered))
        {
            CheckCodeSource();
            CheckMask();
            CheckHref();
            CheckButtonEnabled();
            BindCodes(OptionsSource);
            _lists = null;
            Host?.ColumnChanged(this);
        }
        _rendered = now;
    }

    private void CheckMask()
    {
        if (Type == CellType.Mask && string.IsNullOrEmpty(Mask))
            throw new ArgumentException($"QuroColumn '{Field}': Mask 셀에는 Mask가 필요합니다.", nameof(Mask));
        if (Type != CellType.Mask && Mask is not null)
            throw new ArgumentException($"QuroColumn '{Field}': Mask는 Type이 Mask인 컬럼에만 씁니다.", nameof(Mask));
        ParsedMask = Mask is null ? null : QuroMask.Parse(Mask, nameof(Mask));
    }

    private void CheckButtonEnabled()
    {
        if (Type != CellType.Button && ButtonEnabled is not null)
            throw new ArgumentException($"QuroColumn '{Field}': ButtonEnabled는 Type이 Button인 컬럼에만 씁니다.", nameof(ButtonEnabled));
    }

    private void CheckHref()
    {
        if (Type == CellType.Link && string.IsNullOrEmpty(Href))
            throw new ArgumentException($"QuroColumn '{Field}': Link 셀에는 Href가 필요합니다.", nameof(Href));
        if (Type != CellType.Link && Href is not null)
            throw new ArgumentException($"QuroColumn '{Field}': Href는 Type이 Link인 컬럼에만 씁니다.", nameof(Href));
        HrefParts = Href is null ? null : ParseHref(Href);
    }

    /// <summary>Splits an Href template into literal text and <c>{field}</c> placeholders.</summary>
    private List<(string Text, bool IsField)> ParseHref(string href)
    {
        var parts = new List<(string, bool)>();
        var at = 0;
        while (at < href.Length)
        {
            var open = href.IndexOf('{', at);
            var stray = href.IndexOf('}', at);
            if (stray >= 0 && (open < 0 || stray < open))
                throw new ArgumentException($"QuroColumn '{Field}': Href의 '}}' 앞에 '{{'가 없습니다: {href}", nameof(Href));
            if (open < 0)
            {
                parts.Add((href[at..], false));
                break;
            }
            var close = href.IndexOf('}', open + 1);
            var name = close < 0 ? "" : href[(open + 1)..close];
            if (name.Length == 0 || name.Contains('{'))
                throw new ArgumentException($"QuroColumn '{Field}': Href의 자리 표시가 잘못되었습니다: {href}", nameof(Href));
            if (open > at)
                parts.Add((href[at..open], false));
            parts.Add((name, true));
            at = close + 1;
        }
        return parts;
    }

    private void CheckCodeSource()
    {
        if (OptionsSource is not { } codes)
            return;
        if (Options is not null)
            throw new ArgumentException($"QuroColumn '{Field}': Options와 OptionsSource는 함께 쓸 수 없습니다.", nameof(OptionsSource));
        if (string.IsNullOrEmpty(ValueField) || string.IsNullOrEmpty(TextField))
            throw new ArgumentException($"QuroColumn '{Field}': OptionsSource에는 ValueField와 TextField가 필요합니다.", nameof(OptionsSource));
        if ((FilterField is null) != (ParentField is null))
            throw new ArgumentException($"QuroColumn '{Field}': FilterField와 ParentField는 함께 지정합니다.", nameof(FilterField));
        codes.GetColumn(ValueField);   // ArgumentException for a field the code data set doesn't have
        codes.GetColumn(TextField);
        if (FilterField is not null)
            codes.GetColumn(FilterField);
    }

    private void BindCodes(IQuroDataSet? codes)
    {
        if (ReferenceEquals(codes, _codes))
            return;
        if (_codes is { } old)
        {
            old.ValueChanged -= OnCodesChanged;
            old.RowAdded -= OnCodesChanged;
            old.RowDeleted -= OnCodesChanged;
            old.Loaded -= OnCodesChanged;
        }
        _codes = codes;
        _lists = null;
        if (codes is null)
            return;
        codes.ValueChanged += OnCodesChanged;
        codes.RowAdded += OnCodesChanged;
        codes.RowDeleted += OnCodesChanged;
        codes.Loaded += OnCodesChanged;
    }

    private void OnCodesChanged(object? sender, EventArgs e)
    {
        _lists = null;
        Host?.CodesChanged();
    }

    /// <summary>
    /// Combo list: <see cref="Options"/>, or the code rows of <see cref="OptionsSource"/> for the parent value
    /// (<paramref name="all"/> = every code, for filter values, export and texts without a row).
    /// </summary>
    internal IReadOnlyList<ComboOption>? ListFor(object? parent, bool all = false)
    {
        if (OptionsSource is not { } codes)
            return Options;
        var key = all || FilterField is null ? AllCodes : Convert.ToString(parent, CultureInfo.InvariantCulture);
        if (key is null)
            return [];
        _lists ??= [];
        if (!_lists.TryGetValue(key, out var list))
        {
            list = [];
            foreach (var row in codes.RowKeys)
                if (codes.GetState(row) != RowState.Deleted
                    && (key == AllCodes || Convert.ToString(codes.GetValue(row, FilterField!), CultureInfo.InvariantCulture) == key))
                    list.Add(new ComboOption(codes.GetValue(row, ValueField!),
                        Convert.ToString(codes.GetValue(row, TextField!), CultureInfo.CurrentCulture) ?? ""));
            _lists[key] = list;
        }
        return list;
    }

    internal bool CanFilter => Filterable && Type != CellType.Button && Compute is null;
    internal bool CanSort => Sortable && Type != CellType.Button && Compute is null;
    internal bool CanGroup => Groupable && Type != CellType.Button && Compute is null;

    /// <summary>Removes the column from the grid.</summary>
    public void Dispose()
    {
        BindCodes(null);
        Host?.RemoveColumn(this);
    }
}

internal interface IColumnHost
{
    void AddColumn(QuroColumn column);
    void ColumnChanged(QuroColumn column);
    void CodesChanged();
    void RemoveColumn(QuroColumn column);
    void AddGroup(QuroColumnGroup group);
    void GroupChanged();
    void RemoveGroup(QuroColumnGroup group);
}
