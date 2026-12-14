namespace Quro.Grid.Data;

/// <summary>셀 하나의 검증 오류. 메시지는 리소스 키(<see cref="MessageKey"/>)로만 전달한다.</summary>
public sealed record ValidationError(int RowKey, string Field, string MessageKey);

/// <summary>검증 결과 (Spec 4.4).</summary>
public sealed class ValidationResult
{
    /// <summary>Errors, one per cell.</summary>
    public IReadOnlyList<ValidationError> Errors { get; init; } = [];

    /// <summary>True when there are no errors.</summary>
    public bool IsValid => Errors.Count == 0;
}

/// <summary>검증 메시지 리소스 키.</summary>
public static class ValidationKeys
{
    /// <summary>Required value is missing.</summary>
    public const string Required = "quro.validation.required";
    /// <summary>Value is below the minimum.</summary>
    public const string Min = "quro.validation.min";
    /// <summary>Value is above the maximum.</summary>
    public const string Max = "quro.validation.max";
    /// <summary>Value is not greater than the exclusive minimum.</summary>
    public const string MinExclusive = "quro.validation.minExclusive";
    /// <summary>Value is not less than the exclusive maximum.</summary>
    public const string MaxExclusive = "quro.validation.maxExclusive";
    /// <summary>Value equals the number that is not allowed.</summary>
    public const string NotEqual = "quro.validation.notEqual";
    /// <summary>Text is longer than the column's <see cref="DataSetColumn.MaxLength"/> (A-86).</summary>
    public const string MaxLength = "quro.validation.maxLength";
    /// <summary>Number has more decimal places than the column's <see cref="DataSetColumn.Scale"/> (A-86).</summary>
    public const string Scale = "quro.validation.scale";
}
