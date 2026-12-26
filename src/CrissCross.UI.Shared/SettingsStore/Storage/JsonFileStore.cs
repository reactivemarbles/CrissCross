// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
#if !CRISSCROSS_WINUI
using System.Net;
#endif
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Storage;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <summary>Saves each tracked object's state in a separate JSON file.</summary>
/// <param name="storeFolderPath">The folder that holds the JSON files.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="JsonFileStore"/> class.
/// </remarks>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("JsonFileStore: {FolderPath}")]
[RequiresUnreferencedCode("The store serializes values of any type by reflection.")]
[RequiresDynamicCode("The store serializes values of any type by reflection.")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class JsonFileStore(string storeFolderPath) : IStore
{
    /// <summary>Configures settings serialization, including writing IP addresses as strings.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new IPAddressJsonConverter(), },
    };

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <remarks>
    /// Stores files in the current user's application data folder, under the company and title from the entry assembly when available.
    /// </remarks>
    public JsonFileStore()
        : this(true) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="perUser">Use the current user's application data folder if true, or the shared application data folder if false.</param>
    /// <remarks>
    /// Uses the company and title from the entry assembly as subfolders when available.
    /// </remarks>
    public JsonFileStore(bool perUser)
        : this(
            ConstructPath(
                perUser
                    ? Environment.SpecialFolder.ApplicationData
                    : Environment.SpecialFolder.CommonApplicationData)) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="folder">The system folder under which to store files, using the entry assembly's company and title as subfolders when available.</param>
    public JsonFileStore(Environment.SpecialFolder folder)
        : this(ConstructPath(folder)) { }

    /// <summary>Gets or sets the folder in which the store files will be located.</summary>
    public string FolderPath { get; set; } = storeFolderPath;

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#endif
    /// <summary>Loads the saved values from the tracked object's JSON file.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    /// <returns>A case-insensitive dictionary of values by name, or an empty dictionary if no file exists.</returns>
    /// <remarks>If reading or parsing fails, the store logs the error to debug output and returns any values it has already read.</remarks>
    public IDictionary<string, object?> GetData(string id)
    {
        var filePath = GetfilePath(id);
        Dictionary<string, object?> result = new(comparer: StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(filePath))
        {
            return result;
        }

        try
        {
            using var fs = File.OpenRead(filePath);
            using var doc = JsonDocument.Parse(fs);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return result;
            }

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                AddEntryData(element, result);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }

        return result;
    }

    /// <summary>Writes the named values and their runtime types to a JSON file, replacing the previous file.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    /// <param name="values">The values to save, keyed by name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> or <paramref name="values"/> is null.</exception>
    public void SetData(string id, IDictionary<string, object?> values)
    {
        ArgumentExceptionHelper.ThrowIfNull(id);

        ArgumentExceptionHelper.ThrowIfNull(values);

        var filePath = GetfilePath(id);
        var directory = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(directory))
        {
            _ = Directory.CreateDirectory(directory!);
        }

        using var ms = new MemoryStream();
        using (var writer = new Utf8JsonWriter(ms, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartArray();
            foreach (var kvp in values)
            {
                writer.WriteStartObject();

                // the shared addresses, such as the loopback one, have a private type that has no converter
                var type = kvp.Value is IPAddress ? typeof(IPAddress) : kvp.Value?.GetType();
                writer.WriteString(nameof(Type), type?.AssemblyQualifiedName ?? string.Empty);

                writer.WriteString("Name", kvp.Key);
                writer.WritePropertyName("Value");
                if (kvp.Value is null)
                {
                    writer.WriteNullValue();
                }
                else
                {
                    JsonSerializer.Serialize(writer, kvp.Value, type!, SerializerOptions);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        File.WriteAllBytes(filePath, ms.ToArray());
    }

    /// <summary>Lists the IDs of tracked objects with a JSON file in the store folder.</summary>
    /// <returns>The file names without the .json extension.</returns>
    public IEnumerable<string> ListIds()
    {
        List<string> identifiers = [];
        if (!Directory.Exists(FolderPath))
        {
            return identifiers;
        }

        foreach (var filePath in Directory.GetFiles(FolderPath, "*.json"))
        {
            identifiers.Add(Path.GetFileNameWithoutExtension(filePath));
        }

        return identifiers;
    }

    /// <summary>Deletes the JSON file for a tracked object.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    public void ClearData(string id)
    {
        var filePath = GetfilePath(id);
        if (!File.Exists(filePath))
        {
            return;
        }

        File.Delete(filePath);
    }

    /// <summary>Deletes all JSON files in the store folder.</summary>
    public void ClearAll()
    {
        foreach (var id in ListIds())
        {
            ClearData(id);
        }
    }

    /// <summary>Reads a JSON value when no runtime type is available.</summary>
    /// <param name="element">The JSON value to read.</param>
    /// <returns>A string, number, Boolean, list, or dictionary, or null for null or unrecognized values.</returns>
    private static object? DeserializeUnknown(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => DeserializeNumber(element),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Array => DeserializeArray(element),
            JsonValueKind.Object => DeserializeObject(element),
            _ => null,
        };

    /// <summary>Deserializes a JSON array.</summary>
    /// <param name="element">The array element.</param>
    /// <returns>The materialized array values.</returns>
    private static List<object?> DeserializeArray(JsonElement element)
    {
        List<object?> values = [];
        foreach (var value in element.EnumerateArray())
        {
            values.Add(DeserializeUnknown(value));
        }

        return values;
    }

    /// <summary>Deserializes a JSON object.</summary>
    /// <param name="element">The object element.</param>
    /// <returns>The materialized object properties.</returns>
    private static Dictionary<string, object?> DeserializeObject(JsonElement element)
    {
        Dictionary<string, object?> values = [];
        foreach (var property in element.EnumerateObject())
        {
            values[property.Name] = DeserializeUnknown(property.Value);
        }

        return values;
    }

    /// <summary>Deserializes a JSON number.</summary>
    /// <param name="element">The JSON number to read.</param>
    /// <returns>A 64-bit integer if possible, otherwise a double-precision value, or null if neither conversion succeeds.</returns>
    private static object? DeserializeNumber(JsonElement element)
    {
        if (element.TryGetInt64(out var longValue))
        {
            return longValue;
        }

        return element.TryGetDouble(out var doubleValue) ? doubleValue : null;
    }

    /// <summary>Adds one JSON entry to the result dictionary.</summary>
    /// <param name="element">The JSON element.</param>
    /// <param name="result">The result dictionary.</param>
    private static void AddEntryData(JsonElement element, Dictionary<string, object?> result)
    {
        if (!TryGetEntryName(element, out var name))
        {
            return;
        }

        if (!element.TryGetProperty("Value", out var valueProp))
        {
            result[name] = null;
            return;
        }

        result[name] = DeserializeEntryValue(valueProp, GetEntryValueType(element));
    }

    /// <summary>Deserializes a JSON entry value.</summary>
    /// <param name="valueProp">The value property.</param>
    /// <param name="valueType">The configured value type.</param>
    /// <returns>The deserialized value.</returns>
    private static object? DeserializeEntryValue(JsonElement valueProp, Type? valueType)
    {
        try
        {
            return valueType is null
                ? DeserializeUnknown(valueProp)
                : JsonSerializer.Deserialize(valueProp.GetRawText(), valueType, SerializerOptions);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            return null;
        }
    }

    /// <summary>Reads a JSON string.</summary>
    /// <param name="element">The string element.</param>
    /// <returns>The text, or <see langword="null"/> when it is damaged and is not valid Unicode.</returns>
    private static string? ReadText(JsonElement element)
    {
        try
        {
            return element.GetString();
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>Gets the entry value type from the JSON element.</summary>
    /// <param name="element">The JSON element.</param>
    /// <returns>The value type, or <see langword="null"/>.</returns>
    private static Type? GetEntryValueType(JsonElement element)
    {
        if (!element.TryGetProperty(nameof(Type), out var typeProp) || typeProp.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var typeName = ReadText(typeProp);
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return null;
        }

        try
        {
            return Type.GetType(typeName, throwOnError: false, ignoreCase: false);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            return null;
        }
    }

    /// <summary>Gets the entry name from the JSON element.</summary>
    /// <param name="element">The JSON element.</param>
    /// <param name="name">The entry name.</param>
    /// <returns><c>true</c> if the name was found; otherwise, <c>false</c>.</returns>
    private static bool TryGetEntryName(JsonElement element, [NotNullWhen(true)] out string? name)
    {
        name = null;
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty("Name", out var nameProp)
            || nameProp.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        name = ReadText(nameProp);
        return !string.IsNullOrEmpty(name);
    }

    /// <summary>Builds the store path using the entry assembly's company and title when available.</summary>
    /// <param name="baseFolder">The system folder in which to place the store.</param>
    /// <returns>The combined folder path.</returns>
    private static string ConstructPath(Environment.SpecialFolder baseFolder)
    {
        var companyPart = string.Empty;
        var appNamePart = string.Empty;

        var entryAssembly = Assembly.GetEntryAssembly();
        if (entryAssembly is not null)
        {
            var companyAttribute = (AssemblyCompanyAttribute?)
                Attribute.GetCustomAttribute(entryAssembly, typeof(AssemblyCompanyAttribute));
            if (!string.IsNullOrEmpty(companyAttribute?.Company))
            {
                companyPart = $"{companyAttribute?.Company}\\";
            }

            var titleAttribute = (AssemblyTitleAttribute?)
                Attribute.GetCustomAttribute(entryAssembly, typeof(AssemblyTitleAttribute));
            if (!string.IsNullOrEmpty(titleAttribute?.Title))
            {
                appNamePart = $"{titleAttribute?.Title}\\";
            }
        }

        return Path.Combine(Environment.GetFolderPath(baseFolder), companyPart + appNamePart);
    }

    /// <summary>Builds the path to the JSON file for a tracked object.</summary>
    /// <param name="id">The tracked object's ID.</param>
    /// <returns>The file path in the store folder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetfilePath(string id) => Path.Combine(FolderPath, $"{id}.json");

    /// <summary>Writes IP addresses as JSON strings and reads valid address strings back as IP addresses.</summary>
    private sealed class IPAddressJsonConverter : JsonConverter<IPAddress>
    {
        /// <inheritdoc/>
        public override IPAddress? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                return null;
            }

            var s = reader.GetString();
            return !string.IsNullOrEmpty(s) && IPAddress.TryParse(s, out var ip) ? ip : null;
        }

        /// <inheritdoc/>
        public override void Write(Utf8JsonWriter writer, IPAddress value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value?.ToString());
    }
}
