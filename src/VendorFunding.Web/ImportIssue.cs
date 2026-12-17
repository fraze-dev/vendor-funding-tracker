using VendorFunding.Contracts;
using VendorFunding.Domain;

namespace VendorFunding.Web;

/// <summary>What went wrong with an import, in words for the "Needs attention" list.</summary>
public static class ImportIssue
{
    public static string Describe(SalesImportResponse import) => import.Status switch
    {
        SalesImportStatus.CompletedWithErrors =>
            $"{import.RejectedRows:N0} of {import.TotalRows:N0} {(import.TotalRows == 1 ? "row" : "rows")} rejected; the rest loaded.",
        SalesImportStatus.Failed => import.Error ?? "The file couldn't be read.",
        // The stored message names the original import's id, which means nothing on screen.
        SalesImportStatus.Duplicate => "Same content as a file already loaded, so nothing was loaded again.",
        _ => "",
    };
}
