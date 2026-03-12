using System.Text;
using System.Text.RegularExpressions;

namespace Enabling_Nullability
{
    internal partial class Program
    {
        enum NullableAnnotationContext
        {
            None,
            Enable,
            Disable
        }
        static void Main(string[] args)
        {
            var baseDirectory = GetUserInput("Please enter base Directory", "Invalid input. Please enter a valid base directory.", validator:
                x => !string.IsNullOrEmpty(x) && Directory.Exists(x));
            var projectContext = GetUserSelection(
                "Please enter the nullable annotation context for the project",
                "Invalid selection. Please select a valid option.",
                Enum.GetValues<NullableAnnotationContext>());
            var codeFileContext = GetUserSelection(
                "Please enter the nullable annotation context for the code files",
                "Invalid selection. Please select a valid option.",
                Enum.GetValues<NullableAnnotationContext>());

            foreach (var projectFile in EnumerateProjects(baseDirectory))
            {
                Console.WriteLine($"Processing project file: {projectFile}");
                SetProjectFileNullableContext(projectFile, projectContext);
            }

            foreach (var codefile in EnumerateCodeFiles(baseDirectory))
            {
                Console.WriteLine($"Processing code file: {codefile}");
                SetCodeFileNullableContext(codefile, codeFileContext);
            }
        }

        [GeneratedRegex(@".*<nullable>.*</nullable>.*", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline)]
        private static partial Regex NullableContextProjectRegex();

        [GeneratedRegex(@".*<TargetFramework>net.*</TargetFramework>.*", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline)]
        private static partial Regex TargetFrameworkProjectRegex();

        static void SetProjectFileNullableContext(string projectFile, NullableAnnotationContext context)
        {
            string contextStr = "<nullable>" + context.ToString().ToLower() + "</nullable>";
            StringBuilder contentBuilder = new();
            using (var reader = new StreamReader(projectFile))
            {
                bool writtenNullableDirective = context is NullableAnnotationContext.None;
                var line = reader.ReadLine();
                while (line is not null)
                {
                    if (!NullableContextProjectRegex().IsMatch(line))
                    {
                        contentBuilder.AppendLine(line);
                        if (!writtenNullableDirective && TargetFrameworkProjectRegex().IsMatch(line))
                        {
                            int indexOfTargetFramework = line.IndexOf('<');
                            string indentation = line[..indexOfTargetFramework];
                            contentBuilder.AppendLine(indentation + contextStr);
                            writtenNullableDirective = true;
                        }
                    }
                    line = reader.ReadLine();
                }
            }
            using var writer = new StreamWriter(projectFile);
            writer.Write(contentBuilder);
        }
        static void SetCodeFileNullableContext(string codeFile, NullableAnnotationContext context)
        {
            string contextStr = "#nullable " + context.ToString().ToLower();
            StringBuilder contentBuilder = new();
            using (var reader = new StreamReader(codeFile))
            {
                bool writtenNullableDirective = false;
                var line = reader.ReadLine();
                while (line is not null)
                {
                    if (line.Contains("#nullable"))
                    {
                        if (context is not NullableAnnotationContext.None)
                        {
                            if (!writtenNullableDirective)
                            {
                                line = contextStr;
                                writtenNullableDirective = true;
                            }
                        }
                        else
                        {
                            writtenNullableDirective = true;
                            line = reader.ReadLine();
                            continue;
                        }
                    }
                    contentBuilder.AppendLine(line);
                    line = reader.ReadLine();
                }
                if (!writtenNullableDirective)
                {
                    contentBuilder.Insert(0, contextStr + Environment.NewLine);
                }
            }
            using var writer = new StreamWriter(codeFile);
            writer.Write(contentBuilder);
        }

        static IEnumerable<string> EnumerateProjects(string baseDirectory)
        {
            return Directory.EnumerateFiles(baseDirectory, "*.csproj", SearchOption.AllDirectories);
        }

        static IEnumerable<string> EnumerateCodeFiles(string baseDirectory)
        {
            return Directory.EnumerateFiles(baseDirectory, "*.cs", SearchOption.AllDirectories);
        }

        static string GetUserInput(string initialPrompt, string errorPrompt, int retryCount = int.MaxValue, Func<string?, bool>? validator = null)
        {
            int attempts = 0;
            validator ??= _ => true;
            while (attempts < retryCount)
            {
                Console.WriteLine(initialPrompt);
                string? userInput = Console.ReadLine();
                if (validator(userInput))
                {
                    return userInput;
                }
                Console.WriteLine(errorPrompt);
                attempts++;
            }
            throw new InvalidOperationException("Maximum retry attempts exceeded.");
        }

        static T GetUserInput<T>(string initialPrompt, string errorPrompt, Func<string, T> typeConverter, int retryCount = int.MaxValue, Func<string?, bool>? validator = null)
        {
            string input = GetUserInput(initialPrompt, errorPrompt, retryCount, validator);
            return typeConverter(input);
        }

        static T GetUserSelection<T>(string initialPrompt, string errorPrompt, T[] options, int retryCount = int.MaxValue)
        {
            StringBuilder optionsBuilder = new();
            for (int i = 0; i < options.Length; i++)
            {
                optionsBuilder.AppendLine($"{i + 1}. {options[i]}");
            }
            string initialPromptWithOptions = $"{initialPrompt}\n{optionsBuilder}";
            return GetUserInput(initialPromptWithOptions, errorPrompt, input =>
            {
                if (int.TryParse(input, out int selection) && selection >= 1 && selection <= options.Length)
                {
                    return options[selection - 1];
                }
                throw new FormatException("Invalid selection. Please enter a number corresponding to the options.");
            }, retryCount,
            x =>
            {
                if (int.TryParse(x, out int selection))
                {
                    return selection >= 1 && selection <= options.Length;
                }
                return false;
            });
        }
    }
}
