using System.Text.RegularExpressions;

public static class GitTagValidator
{
  private static readonly Regex InvalidCharsRegex =
      new Regex(@"[\s~^:?*\[\\]", RegexOptions.Compiled);

  public static bool IsValidTagName(string tagName, out string error)
  {
    error = string.Empty;

    if (string.IsNullOrWhiteSpace(tagName))
    {
      error = "Le nom du tag est vide.";
      return false;
    }

    if (InvalidCharsRegex.IsMatch(tagName))
    {
      error = "Le nom du tag contient des caractères interdits ou des espaces.";
      return false;
    }

    if (tagName.Contains(".."))
    {
      error = "Le nom du tag ne peut pas contenir '..'.";
      return false;
    }

    if (tagName.StartsWith("/") || tagName.EndsWith("/"))
    {
      error = "Le nom du tag ne peut pas commencer ou finir par '/'.";
      return false;
    }

    if (tagName.EndsWith("."))
    {
      error = "Le nom du tag ne peut pas se terminer par un point.";
      return false;
    }

    return true;
  }
}
