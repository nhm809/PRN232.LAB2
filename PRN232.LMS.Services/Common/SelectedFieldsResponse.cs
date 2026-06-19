using System.Globalization;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace PRN232.LMS.Services.Common;

public sealed class SelectedFieldsResponse : IXmlSerializable
{
    [JsonExtensionData]
    public Dictionary<string, object?> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public XmlSchema? GetSchema()
    {
        return null;
    }

    public void ReadXml(XmlReader reader)
    {
        reader.Skip();
    }

    public void WriteXml(XmlWriter writer)
    {
        foreach (var field in Fields)
        {
            writer.WriteStartElement(XmlConvert.EncodeLocalName(field.Key));
            WriteValue(writer, field.Value);
            writer.WriteEndElement();
        }
    }

    private static void WriteValue(XmlWriter writer, object? value)
    {
        if (value is null)
        {
            writer.WriteAttributeString("nil", "true");
            return;
        }

        if (value is string or char or bool
            || value.GetType().IsPrimitive
            || value is decimal or DateTime or DateTimeOffset or Guid or TimeSpan
            || value.GetType().IsEnum)
        {
            writer.WriteString(Convert.ToString(value, CultureInfo.InvariantCulture));
            return;
        }

        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add(string.Empty, string.Empty);
        new XmlSerializer(value.GetType()).Serialize(writer, value, namespaces);
    }
}
