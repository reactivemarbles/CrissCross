// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Storage;
#else
namespace CrissCross.Avalonia.UI.Storage;
#endif

/// <summary>An implementation of IStore that saves data to a JSON file. Each ID has its own file, named <c>{id}.json</c>, in <see cref="FolderPath"/>.</summary>
[System.Diagnostics.DebuggerDisplay("JsonFileStore: {FolderPath}")]
[System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
    "Arbitrary runtime value types require dynamic JSON serialization metadata.")]
[System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
    "Arbitrary runtime value types and assembly metadata may be removed by trimming.")]
public class JsonFileStore : IStore
{
    /// <summary>Name of the serialized type metadata property.</summary>
    private const string TypePropertyName = nameof(Type);

    /// <summary>Options used to convert stored values to and from JSON.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = false, DefaultIgnoreCondition = JsonIgnoreCondition.Never, };

    /// <summary>Options used to write indented JSON to disk.</summary>
    private static readonly JsonWriterOptions WriterOptions = new() { Indented = true };

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class. It stores files in the per-user application data folder.</summary>
    public JsonFileStore()
        : this(true) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonFileStore"/> class.
    /// Creates a JsonFileStore that will store files in a per-user or per-machine folder.
    /// </summary>
    /// <param name="perUser">
    /// Specifies which folder stores the data. <c>true</c> uses the per-user application data folder; <c>false</c> uses the shared, per-machine one.
    /// The company and title of the entry assembly, when set, become subfolders.
    /// </param>
    public JsonFileStore(bool perUser)
        : this(
            ConstructPath(
                perUser
                    ? Environment.SpecialFolder.ApplicationData
                    : Environment.SpecialFolder.CommonApplicationData)) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="storeFolderPath">The folder inside which the json files for tracked objects will be stored.</param>
    public JsonFileStore(string storeFolderPath) => FolderPath = storeFolderPath;

    /// <summary>Gets or sets the folder in which the store files will be located.</summary>
    public string FolderPath { get; set; }

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The JSON serializer does not support a saved value type.</exception>
    /// <remarks>
    /// Names are matched without regard to letter case. A missing file gives an empty dictionary.
    /// File access errors and invalid JSON are ignored, and the result holds only the entries read before the error.
    /// A value that cannot be converted from JSON is returned as <see langword="null"/>.
    /// When the saved type cannot be found, numbers become <see cref="long"/> or <see cref="double"/>, objects become dictionaries and arrays become lists.
    /// </remarks>
    public IDictionary<string, object?> GetData(string id)
    {
        var filePath = GetFilePath(id);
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
                if (TryReadEntry(element, out var name, out var value))
                {
                    result[name] = value;
                }
            }
        }
        catch (IOException)
        {
            // swallow errors to keep previous behaviour (ignore corrupted file)
        }
        catch (JsonException)
        {
            // swallow errors to keep previous behaviour (ignore corrupted file)
        }
        catch (UnauthorizedAccessException)
        {
            // swallow errors to keep previous behaviour (ignore corrupted file)
        }

        return result;
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> or <paramref name="values"/> is <see langword="null"/>.</exception>
    /// <exception cref="NotSupportedException">The JSON serializer does not support the type of a value.</exception>
    /// <remarks>This method creates the folder if needed and replaces any existing file. It saves each value with its type name. File errors are not caught.</remarks>
    public void SetData(string id, IDictionary<string, object?> values)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(values);

        var filePath = GetFilePath(id);
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            _ = Directory.CreateDirectory(directory);
        }

        using var ms = new MemoryStream();
        using (var writer = new Utf8JsonWriter(ms, WriterOptions))
        {
            writer.WriteStartArray();
            foreach (var kvp in values)
            {
                writer.WriteStartObject();
                if (kvp.Value is not null)
                {
                    writer.WriteString(TypePropertyName, kvp.Value.GetType().AssemblyQualifiedName);
                }
                else
                {
                    writer.WriteString(TypePropertyName, string.Empty);
                }

                writer.WriteString("Name", kvp.Key);
                writer.WritePropertyName("Value");
                if (kvp.Value is null)
                {
                    writer.WriteNullValue();
                }
                else
                {
                    JsonSerializer.Serialize(writer, kvp.Value, kvp.Value.GetType(), SerializerOptions);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        File.WriteAllBytes(filePath, ms.ToArray());
    }

    /// <inheritdoc/>
    public IEnumerable<string> ListIds()
    {
        if (!Directory.Exists(FolderPath))
        {
            yield break;
        }

        foreach (var filePath in Directory.EnumerateFiles(FolderPath, "*.json"))
        {
            var id = Path.GetFileNameWithoutExtension(filePath);
            if (id is not null)
            {
                yield return id;
            }
        }
    }

    /// <inheritdoc/>
    public void ClearData(string id)
    {
        var filePath = GetFilePath(id);
        if (!File.Exists(filePath))
        {
            return;
        }

        File.Delete(filePath);
    }

    /// <inheritdoc/>
    public void ClearAll()
    {
        foreach (var id in ListIds())
        {
            ClearData(id);
        }
    }

    /// <summary>Converts a JSON element to a plain .NET value when its saved type is not known.</summary>
    /// <param name="element">The JSON element.</param>
    /// <returns>A string, number, Boolean, list or dictionary, or <see langword="null"/> for JSON null and other kinds.</returns>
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

    /// <summary>Tries to read one stored entry from a JSON element.</summary>
    /// <param name="element">The source JSON element.</param>
    /// <param name="name">The entry name.</param>
    /// <param name="value">The entry value.</param>
    /// <returns><see langword="true"/> when an entry name was found.</returns>
    private static bool TryReadEntry(JsonElement element, out string name, out object? value)
    {
        name = string.Empty;
        value = null;

        if (element.ValueKind != JsonValueKind.Object || !TryReadName(element, out name))
        {
            return false;
        }

        var valueType = ReadValueType(element);
        if (!element.TryGetProperty("Value", out var valueProp))
        {
            return true;
        }

        value = DeserializeValue(valueProp, valueType);
        return true;
    }

    /// <summary>Tries to read an entry name.</summary>
    /// <param name="element">The source JSON element.</param>
    /// <param name="name">The entry name.</param>
    /// <returns><see langword="true"/> when a non-empty name was found.</returns>
    private static bool TryReadName(JsonElement element, out string name)
    {
        name = string.Empty;
        if (!element.TryGetProperty("Name", out var nameProp) || nameProp.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        name = nameProp.GetString() ?? string.Empty;
        return name.Length != 0;
    }

    /// <summary>Reads the stored value type when it can be resolved.</summary>
    /// <param name="element">The source JSON element.</param>
    /// <returns>The resolved type, or <see langword="null"/>.</returns>
    private static Type? ReadValueType(JsonElement element)
    {
        if (!element.TryGetProperty(TypePropertyName, out var typeProp) || typeProp.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var typeName = typeProp.GetString();
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return null;
        }

        try
        {
            return Type.GetType(typeName, throwOnError: false, ignoreCase: false);
        }
        catch (TypeLoadException)
        {
            return null;
        }
    }

    /// <summary>Deserializes one stored value.</summary>
    /// <param name="valueProp">The JSON value element.</param>
    /// <param name="valueType">The resolved value type.</param>
    /// <returns>The deserialized value.</returns>
    private static object? DeserializeValue(JsonElement valueProp, Type? valueType)
    {
        try
        {
            return valueType is null
                ? DeserializeUnknown(valueProp)
                : JsonSerializer.Deserialize(valueProp.GetRawText(), valueType, SerializerOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Deserializes a JSON array without intermediate LINQ enumerables.</summary>
    /// <param name="element">The JSON array.</param>
    /// <returns>The corresponding list.</returns>
    private static List<object?> DeserializeArray(JsonElement element)
    {
        var values = new List<object?>();
        foreach (var item in element.EnumerateArray())
        {
            values.Add(DeserializeUnknown(item));
        }

        return values;
    }

    /// <summary>Deserializes a JSON object without intermediate LINQ enumerables.</summary>
    /// <param name="element">The JSON object.</param>
    /// <returns>The corresponding dictionary.</returns>
    private static Dictionary<string, object?> DeserializeObject(JsonElement element)
    {
        var values = new Dictionary<string, object?>();
        foreach (var property in element.EnumerateObject())
        {
            values[property.Name] = DeserializeUnknown(property.Value);
        }

        return values;
    }

    /// <summary>Converts a JSON number to a .NET number.</summary>
    /// <param name="element">The JSON number.</param>
    /// <returns>A <see cref="long"/> if the number fits, otherwise a <see cref="double"/>, or <see langword="null"/> if neither can hold it.</returns>
    private static object? DeserializeNumber(JsonElement element)
    {
        if (element.TryGetInt64(out var longValue))
        {
            return longValue;
        }

        return element.TryGetDouble(out var doubleValue) ? doubleValue : null;
    }

    /// <summary>Builds the store folder path from a system folder and the entry assembly's company and title.</summary>
    /// <param name="baseFolder">The system folder to start from.</param>
    /// <returns>The store folder path. A missing company or title is left out.</returns>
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
                companyPart = $"{companyAttribute.Company}{Path.DirectorySeparatorChar}";
            }

            var titleAttribute = (AssemblyTitleAttribute?)
                Attribute.GetCustomAttribute(entryAssembly, typeof(AssemblyTitleAttribute));
            if (!string.IsNullOrEmpty(titleAttribute?.Title))
            {
                appNamePart = $"{titleAttribute.Title}{Path.DirectorySeparatorChar}";
            }
        }

        return Path.Combine(Environment.GetFolderPath(baseFolder), companyPart + appNamePart);
    }

    /// <summary>Builds the path of the file that stores an ID.</summary>
    /// <param name="id">The store ID, used as the file name without extension.</param>
    /// <returns>The full file path inside <see cref="FolderPath"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetFilePath(string id) => Path.Combine(FolderPath, $"{id}.json");
}
