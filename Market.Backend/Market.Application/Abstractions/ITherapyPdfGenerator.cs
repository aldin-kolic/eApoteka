using Market.Application.Modules.Therapies.Queries.GetPdf;

namespace Market.Application.Abstractions;

/// <summary>
/// Draws the therapy PDF. The handler collects the data and checks access; the implementation only draws.
/// </summary>
public interface ITherapyPdfGenerator
{
    /// <returns>Content of the PDF file.</returns>
    byte[] Generate(TherapyPdfData data);
}
