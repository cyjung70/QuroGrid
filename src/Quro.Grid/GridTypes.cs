using System.Text.Json.Serialization;

namespace Quro.Grid;

/// <summary>셀 타입 (Spec 4.6, P0).</summary>
// JSON(저장 API 요청 등)에는 이름으로 쓴다 (GS-054)
[JsonConverter(typeof(JsonStringEnumConverter<CellType>))]
public enum CellType
{
    /// <summary>Free text.</summary>
    Text,
    /// <summary>Number shown with the column format.</summary>
    Number,
    /// <summary>Amount whose decimals follow the row currency.</summary>
    Currency,
    /// <summary>Date.</summary>
    Date,
    /// <summary>Value chosen from a list of options.</summary>
    Combo,
    /// <summary>Check box.</summary>
    Check,
    /// <summary>Code entered or picked with a lookup popup.</summary>
    Popup,
    /// <summary>Button that raises OnCellButtonClick.</summary>
    Button,
    /// <summary>
    /// Text typed into <see cref="QuroColumn.Mask"/> (A-56). Stores only the typed characters; shows the fixed ones.
    /// </summary>
    Mask,
    /// <summary>
    /// Image from a URL string value (A-56). Not editable; fits the row height. Alt text from
    /// <see cref="QuroColumn.TextField"/>; click, Enter and Space raise OnCellClick.
    /// </summary>
    Image,
    /// <summary>
    /// Static text (A-56). Works like a <see cref="QuroColumn.ReadOnly"/> Text cell (focus, copy, filter, sort) and
    /// only looks different (label color, <c>--quro-label</c>).
    /// </summary>
    Label,
    /// <summary>
    /// Text drawn as a link to <see cref="QuroColumn.Href"/> filled from the row (A-81). Read-only like
    /// <see cref="Label"/>. A click or Enter follows the link without a server call, through the unsaved-changes
    /// check (A-20); Ctrl and middle click open a new tab.
    /// </summary>
    Link,
}

/// <summary>
/// Cell look returned by <see cref="QuroColumn.CellStyle"/> (A-59). A fixed set, not CSS: each tone is a class
/// <c>quro-tone-*</c> colored from the <c>--quro-tone-*</c> theme tokens.
/// </summary>
[Flags]
public enum CellTone
{
    /// <summary>Default look.</summary>
    None = 0,
    /// <summary>Red text (e.g. negative amount).</summary>
    Danger = 1,
    /// <summary>Green text.</summary>
    Success = 2,
    /// <summary>Grey text.</summary>
    Muted = 4,
    /// <summary>Light background.</summary>
    Highlight = 8,
    /// <summary>Bold text.</summary>
    Bold = 16,
}

/// <summary>합계 행 집계 (Spec 4.5).</summary>
// JSON(저장 API 요청 등)에는 이름으로 쓴다 (GS-054)
[JsonConverter(typeof(JsonStringEnumConverter<Aggregate>))]
public enum Aggregate
{
    /// <summary>No footer value.</summary>
    None,
    /// <summary>Sum of the column.</summary>
    Sum,
    /// <summary>How many rows have a value (A-76). Null and empty text don't count. Any column except Button. Shown as a whole number.</summary>
    Count,
    /// <summary>Average of the numbers, skipping blanks (A-76). Blank on other kinds of column and when there are no values.</summary>
    Avg,
    /// <summary>Smallest number or earliest date (A-76). Blank on other kinds of column and when there are no values.</summary>
    Min,
    /// <summary>Largest number or latest date (A-76). Blank on other kinds of column and when there are no values.</summary>
    Max,
}

/// <summary>삭제 표시 행의 화면 처리 (O-02 잠정안: 기본 숨김).</summary>
public enum DeletedRowDisplay
{
    /// <summary>Deleted rows are hidden.</summary>
    Hide,
    /// <summary>Deleted rows are shown with a strikethrough.</summary>
    Strikethrough,
}

/// <summary>코드도움 요청 계기 (Addendum A-16).</summary>
public enum PopupTrigger
{
    /// <summary>Popup 셀 확정(Tab·Enter·셀 이탈) 시 조회 결과가 여러 건</summary>
    Commit,

    /// <summary>F4 키</summary>
    F4,
}

/// <summary>Combo 셀 목록 항목 (공통코드). <see cref="Text"/>는 화면 표시용 데이터(코드 명칭)다.</summary>
public sealed record ComboOption(object? Value, string Text);

/// <summary>Level of a row badge (A-83). The icon and color come from CSS.</summary>
public enum RowBadgeLevel
{
    /// <summary>Information (an "i").</summary>
    Info,
    /// <summary>Done or approved (a check).</summary>
    Success,
    /// <summary>Needs attention (an exclamation mark).</summary>
    Warning,
    /// <summary>Blocked or failed (a cross).</summary>
    Error,
}

/// <summary>
/// A badge the app gives a row (A-83, <see cref="QuroGrid{TItem}.RowBadge"/>), shown in the row state column in place of the edit state.
/// </summary>
/// <param name="Level">Picks the icon and color.</param>
/// <param name="TooltipKey">Resource key of the tooltip and accessible name.</param>
public sealed record RowBadge(RowBadgeLevel Level, string TooltipKey);

/// <summary>Enter 확정 후 이동 방향 (O-05 결정: 기본 오른쪽).</summary>
public enum EnterDirection
{
    /// <summary>Move to the next cell on the right.</summary>
    Right,
    /// <summary>Move to the cell below.</summary>
    Down,
}
