using System;

namespace ValidateGitTag
{
  internal class Program
  {
    static void Main()
    {
      Action<string> Display = Console.WriteLine;
      Display("Validation d'un tag pour GIT");
      var tag1 = "V1.2.3-version-finale";
      string errorValidation = string.Empty;
      bool isValid = GitTagValidator.IsValidTagName(tag1, out errorValidation);
      Console.WriteLine(errorValidation);
      if (string.IsNullOrEmpty(errorValidation))
      {
        Display("pas d'erreur");
      }
      else
      {
        Display($"L'erreur est : {errorValidation}");
      }

      Display($"Le tag : {tag1} est-il valide : {GitTagValidator.IsValidTagName(tag1, out errorValidation)}" );

      string tag = "v1.0.0-release 22";
      Display($"Le tag : {tag} est-il valide ?");
      if (GitTagValidator.IsValidTagName(tag, out var error))
      {
        Console.WriteLine("Tag valide ok");
      }
      else
      {
        Console.WriteLine($"Tag invalide : {error}");
      }

      Display("Press any key to exit:");
      Console.ReadKey();
    }
  }
}
