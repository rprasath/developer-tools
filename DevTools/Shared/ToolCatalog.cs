namespace DevTools.Shared;

internal sealed record ToolInfo(string Title, string Description, string Route,
                                string Category, string IconClasses, string IconSvg);

internal static class ToolCatalog
{
    public static IReadOnlyList<string> Categories { get; } = ["Text & data", "IDs & tokens", "Date & time"];

    public static IReadOnlyList<ToolInfo> Tools { get; } =
    [
        new ToolInfo(
            Title: "Line Break Toolkit",
            Description: "Turn pasted lines into CSV, quoted lists, joins, and SQL helper snippets.",
            Route: "replacelinebreaks",
            Category: "Text & data",
            IconClasses: "bg-blue-100 text-blue-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M7.5 8.25h9m-9 3H12m-9.75 1.51c0 1.6 1.123 2.994 2.707 3.227 1.129.166 2.27.293 3.423.379.35.026.67.21.865.501L12 21l2.755-4.133a1.14 1.14 0 01.865-.501 48.172 48.172 0 003.423-.379c1.584-.233 2.707-1.626 2.707-3.228V6.741c0-1.602-1.123-2.995-2.707-3.228A48.394 48.394 0 0012 3c-2.392 0-4.744.175-7.043.513C3.373 3.746 2.25 5.14 2.25 6.741v6.018z\" /></svg>"),
        new ToolInfo(
            Title: "SQL Formatter",
            Description: "Format SQL in place with clause breaks, indentation, and keyword casing options.",
            Route: "sqlformatter",
            Category: "Text & data",
            IconClasses: "bg-sky-100 text-sky-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M4.5 6.75h15m-15 4.5h9m-9 4.5h15\" /></svg>"),
        new ToolInfo(
            Title: "Tabular Data Formatter",
            Description: "Convert Excel/CSV/JSON table data to Markdown, SQL, CSV, or JSON formats.",
            Route: "tabulardata",
            Category: "Text & data",
            IconClasses: "bg-teal-100 text-teal-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M3 6.75h18M3 12h18M3 17.25h18M9 6.75v10.5m6-10.5v10.5\" /></svg>"),
        new ToolInfo(
            Title: "String Workbench",
            Description: "Transform text using JSON/SQL formatting, casing, encoding, and line operations.",
            Route: "stringformatter",
            Category: "Text & data",
            IconClasses: "bg-purple-100 text-purple-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M3 4.5h18M3 9h18M9 13.5h6M4.5 18h15\" /></svg>"),
        new ToolInfo(
            Title: "JSON Refiner",
            Description: "Validate, format, minify, sort, and prune JSON fields with transform options.",
            Route: "jsonrefiner",
            Category: "Text & data",
            IconClasses: "bg-yellow-100 text-yellow-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M6.75 7.5l3 2.25-3 2.25m4.5 0h3m-9 8.25h13.5A2.25 2.25 0 0021 18V6a2.25 2.25 0 00-2.25-2.25H5.25A2.25 2.25 0 003 6v12a2.25 2.25 0 002.25 2.25z\" /></svg>"),
        new ToolInfo(
            Title: "JSON to Code",
            Description: "Generate C# classes and TypeScript interfaces directly from JSON payloads.",
            Route: "jsontocode",
            Category: "Text & data",
            IconClasses: "bg-cyan-100 text-cyan-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M8.25 6.75l-3.5 3.5 3.5 3.5m7.5-7l3.5 3.5-3.5 3.5M13.5 5.25l-3 13.5\" /></svg>"),
        new ToolInfo(
            Title: "Diff Viewer",
            Description: "Compare two texts with Monaco diff, side-by-side view, and fullscreen mode.",
            Route: "compare",
            Category: "Text & data",
            IconClasses: "bg-red-100 text-red-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M19.5 12c0-1.232-.046-2.453-.138-3.662a4.006 4.006 0 00-3.7-3.7 48.678 48.678 0 00-7.324 0 4.006 4.006 0 00-3.7 3.7c-.017.22-.032.441-.046.662M19.5 12l3-3m-3 3l-3-3m-12 3c0 1.232.046 2.453.138 3.662a4.006 4.006 0 003.7 3.7 48.656 48.656 0 007.324 0 4.006 4.006 0 003.7-3.7c.017-.22.032-.441.046-.662M4.5 12l3 3m-3-3l-3 3\" /></svg>"),
        new ToolInfo(
            Title: "GUID Helpers",
            Description: "Generate GUIDs and convert between GUID and Long/Int values.",
            Route: "guidhelpers",
            Category: "IDs & tokens",
            IconClasses: "bg-green-100 text-green-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M9.75 3.104v5.714a2.25 2.25 0 01-.659 1.591L5 14.5M9.75 3.104c-.251.023-.501.05-.75.082m.75-.082a24.301 24.301 0 014.5 0m0 0v5.714c0 .597.237 1.17.659 1.591L19.8 15.3M14.25 3.104c.251.023.501.05.75.082M19.8 15.3l-1.57.393A9.065 9.065 0 0112 15a9.065 9.065 0 00-6.23-.693L5 14.5m14.8.8l1.402 1.402c1.232 1.232.65 3.318-1.067 3.611A48.309 48.309 0 0112 21c-2.773 0-5.491-.235-8.135-.687-1.718-.293-2.3-2.379-1.067-3.61L5 14.5\" /></svg>"),
        new ToolInfo(
            Title: "Unix Timestamp Converter",
            Description: "Convert Unix timestamps and date/time values in seconds or milliseconds.",
            Route: "unixtimestamp",
            Category: "Date & time",
            IconClasses: "bg-indigo-100 text-indigo-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M12 6v6l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z\" /></svg>"),
        new ToolInfo(
            Title: "Time Zone Converter",
            Description: "Convert a time across global zones with quick multi-region comparison.",
            Route: "timezone",
            Category: "Date & time",
            IconClasses: "bg-lime-100 text-lime-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M12 21a9 9 0 100-18 9 9 0 000 18z\" /><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M12 3c1.657 1.657 3 4.343 3 9s-1.343 7.343-3 9m0-18c-1.657 1.657-3 4.343-3 9s1.343 7.343 3 9\" /><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M4.5 9h15M4.5 15h15\" /></svg>"),
        new ToolInfo(
            Title: "JWT Decoder",
            Description: "Read JWT headers and claims and check token details.",
            Route: "jwtdecoder",
            Category: "IDs & tokens",
            IconClasses: "bg-emerald-100 text-emerald-600",
            IconSvg: "<svg xmlns=\"http://www.w3.org/2000/svg\" fill=\"none\" viewBox=\"0 0 24 24\" stroke-width=\"1.5\" stroke=\"currentColor\" class=\"w-5 h-5\"><path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M16.5 10.5V6.75A2.25 2.25 0 0014.25 4.5h-9A2.25 2.25 0 003 6.75v10.5A2.25 2.25 0 005.25 19.5h9a2.25 2.25 0 002.25-2.25V13.5m0-3l3 3m-3-3l-3 3\" /></svg>")
    ];
}
