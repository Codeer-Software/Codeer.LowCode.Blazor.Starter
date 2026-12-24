using System.Text;
using System.Text.RegularExpressions;

namespace StarterTool
{
    /// <summary>
    /// Writes the customer-shaped application folder: what a user gets from the Visual Studio template, plus the
    /// documents Claude Code works with. Used by the Claude Code setup procedure (AIForDeveloper/claude-code-setup.md)
    /// after downloading the repository, so that the user's folder holds only their application, not this repository.
    ///
    ///   &lt;dest&gt;/
    ///     CLAUDE.md  AGENTS.md            (maintainer-only blocks removed, paths rewritten)
    ///     AIForDeveloper/claude-code-setup.md  claude-code-update.md
    ///     AIForDeveloper/settings.local.json.sample  hooks/*.ps1   (root-level hooks; the designer's developer-workspace fills in the exe path)
    ///     AIForDeveloper/starter-origin.json   (the exported Starter commit; the base of an update)
    ///     .claude/settings.json                (the shared Claude Code settings)
    ///     .vscode/  .gitignore  LICENSE
    ///     Source/LowCodeApp.sln
    ///     Source/LowCodeApp.Server  LowCodeApp.Client  LowCodeApp.Client.Shared  LowCodeApp.Designer  LowCodeApp.LicenseRegisterCli
    ///     (--maui adds LowCodeApp.Maui)
    ///
    /// The projects are the Cookie variant's template projects (VariantProject.InVsix) with project references flattened
    /// to side-by-side folders, exactly like the VSIX template. Paths in the documents are rewritten from the repository
    /// layout (Source/Hosts/Cookie/X, Source/Hosts/Common/X) to the application layout (Source/X).
    /// Text between "&lt;!-- maintainer-only --&gt;" and "&lt;!-- /maintainer-only --&gt;" is dropped.
    /// Target frameworks and package versions are exported as they are in the repository.
    /// </summary>
    public class AppExporter
    {
        readonly string _root;
        public const string DefaultVariant = "Cookie";

        public AppExporter(string root)
        {
            _root = root;
        }

        /// <param name="starterCommit">The Starter commit being exported (the setup downloads the zip of that commit). Recorded in
        /// AIForDeveloper/starter-origin.json so that an update can export the same commit again as the base of a 3-way comparison.</param>
        public void Run(string dest, bool withMaui, string? starterCommit)
        {
            var sourceDir = Path.Combine(dest, Repository.SourceDir);
            if (Directory.Exists(sourceDir) && Directory.EnumerateFileSystemEntries(sourceDir).Any())
                throw new InvalidOperationException($"{sourceDir} already exists and is not empty.");
            Directory.CreateDirectory(sourceDir);

            var variant = Variant.All.Single(v => v.Name == DefaultVariant);
            var projects = variant.Projects.Where(p => p.InVsix).Select(p => (project: p, variant: variant.Name)).ToList();
            if (withMaui)
            {
                var maui = Variant.All.Single(v => v.Name == "Maui");
                foreach (var p in maui.Projects.Where(p => p.InVsix && projects.All(x => x.project.Name != p.Name)))
                    projects.Add((p, maui.Name));
            }

            var entries = new List<(string csproj, string folder, bool deploy)>();
            foreach (var (project, variantName) in projects)
            {
                var src = project.MasterDir(_root, variantName);
                var dst = Path.Combine(sourceDir, project.ProjectName);
                Repository.CopyProject(src, dst, (relative, text) =>
                {
                    if (!relative.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)) return text;
                    return Repository.FlattenProjectReferences(text);
                });
                entries.Add((Path.Combine(dst, project.ProjectName + ".csproj"), project.SolutionFolder, project.Deploy));
                Console.WriteLine($"exported {project.ProjectName}");
            }
            Assembler.CreateSolution(sourceDir, Repository.AppName, entries);
            Console.WriteLine($"created Source/{Repository.AppName}.sln");

            //Documents and settings that belong to the application folder (not to this repository).
            foreach (var relative in new[]
            {
                "CLAUDE.md", "AGENTS.md",
                Path.Combine("AIForDeveloper", "claude-code-setup.md"),
                Path.Combine("AIForDeveloper", "claude-code-update.md"),
                //the root-level hook scripts and the permissions/hooks template the designer's developer-workspace fills in
                Path.Combine("AIForDeveloper", "settings.local.json.sample"),
                Path.Combine("AIForDeveloper", "hooks", "refresh-design-workspaces.ps1"),
                Path.Combine("AIForDeveloper", "hooks", "license-guard-root.ps1"),
                //tells a machine that has just cloned the application folder what is still missing (called from the shared .claude/settings.json)
                Path.Combine("AIForDeveloper", "hooks", "check-local-setup.ps1"),
                //the shared Claude Code settings (settings.local.json next to it is generated by the designer's developer-workspace)
                Path.Combine(".claude", "settings.json"),
                ".gitignore", "LICENSE",
            })
                CopyText(relative, dest);
            foreach (var file in Directory.EnumerateFiles(Path.Combine(_root, ".vscode"), "*.json"))
                CopyText(Path.Combine(".vscode", Path.GetFileName(file)), dest);
            var origin = new { starterCommit, maui = withMaui };
            File.WriteAllText(Path.Combine(dest, UpdateDiff.OriginFile),
                System.Text.Json.JsonSerializer.Serialize(origin, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }) + "\n", new UTF8Encoding(false));
            Console.WriteLine("exported CLAUDE.md, AGENTS.md, AIForDeveloper/, .claude/settings.json, .vscode/, .gitignore, LICENSE");

            //Fonts for PDF output (FontFileDirectory): Noto Sans JP (SIL Open Font License 1.1; OFL.txt goes with them).
            var fontSrc = Path.Combine(Repository.Hosts(_root), Repository.CommonDir, "Font");
            if (Directory.Exists(fontSrc))
            {
                var fontDst = Path.Combine(dest, "Local", "Font");
                Directory.CreateDirectory(fontDst);
                foreach (var file in Directory.EnumerateFiles(fontSrc))
                    File.Copy(file, Path.Combine(fontDst, Path.GetFileName(file)), true);
                Console.WriteLine("exported Local/Font (" + string.Join(", ", Directory.EnumerateFiles(fontSrc).Select(Path.GetFileName)) + ")");
            }
        }

        void CopyText(string relative, string dest)
        {
            var src = Path.Combine(_root, relative);
            if (!File.Exists(src)) return;
            var target = Path.Combine(dest, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            //Keep the BOM of the source: Windows PowerShell 5.1 reads a script without BOM as the ANSI code page (text it prints gets garbled).
            var bytes = File.ReadAllBytes(src);
            var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            File.WriteAllText(target, ToAppLayout(File.ReadAllText(src)), new UTF8Encoding(hasBom));
        }

        /// <summary>Repository layout → application layout, maintainer-only blocks removed.</summary>
        public static string ToAppLayout(string text)
        {
            text = Regex.Replace(text, @"<!--\s*maintainer-only\s*-->.*?<!--\s*/maintainer-only\s*-->\r?\n?", "", RegexOptions.Singleline);
            //Source/Hosts/Cookie/X, Source/Hosts/Common/X, Source/Hosts/<VARIANT>/X, Source/Hosts/Maui/X -> Source/X (both slash styles, escaped or not)
            text = Regex.Replace(text, @"Source((?:\\\\|\\|/))Hosts\1(?:Cookie|Common|Maui|<VARIANT>|<Variant>)\1", "Source$1");
            return text;
        }
    }
}
