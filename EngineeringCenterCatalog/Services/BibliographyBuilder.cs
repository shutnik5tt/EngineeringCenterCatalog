using System.Text;
using EngineeringCenterCatalog.Models;

namespace EngineeringCenterCatalog.Services;

public static class BibliographyBuilder
{
    public static string Build(Publication publication)
    {
        var text = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(publication.Authors))
        {
            text.Append(publication.Authors.Trim()).Append(' ');
        }

        text.Append(publication.Title.Trim());

        var details = new List<string>();
        if (!string.IsNullOrWhiteSpace(publication.Publisher))
        {
            details.Add(publication.Publisher.Trim());
        }
        if (publication.Year != null)
        {
            details.Add(publication.Year.Value.ToString());
        }
        if (details.Count > 0)
        {
            text.Append(". – ").Append(string.Join(", ", details));
        }
        text.Append('.');

        if (!string.IsNullOrWhiteSpace(publication.ISBN))
        {
            text.Append(" – ISBN ").Append(publication.ISBN.Trim()).Append('.');
        }
        if (!string.IsNullOrWhiteSpace(publication.DOI))
        {
            text.Append(" – DOI: ").Append(publication.DOI.Trim()).Append('.');
        }

        return text.ToString();
    }
}
