using System.ComponentModel.DataAnnotations;

namespace Quro.Grid.Sample.Data;

/// <summary>Invoice row for the Link cell sample page (/links, GS-113).</summary>
public sealed class SampleInvoice
{
    [Key]
    public int Id { get; set; }

    /// <summary>Invoice number (Link cell).</summary>
    public string? InvoiceNo { get; set; }

    /// <summary>Supplier name (editable, to make unsaved changes).</summary>
    public string? Supplier { get; set; }
}
