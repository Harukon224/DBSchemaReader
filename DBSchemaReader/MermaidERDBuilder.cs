using System;
using System.Collections.Generic;
using System.Text;
using DBSchemaToMermaid.Models;

namespace DBSchemaReader
{
    public class MermaidERDBuilder(string columnDataTemplate)
    {
        public string ColumnDataTemplate { get; } = columnDataTemplate;

        public string GetERDiagramText(ISchema schema)
        {
            var erDiagramSB = new StringBuilder();
            erDiagramSB.AppendLine("erDiagram");

            foreach (var table in schema.Tables)
            {
                erDiagramSB.AppendLine($"{table.Name} {{");

                foreach (var column in table.Columns)
                {
                    var keys = new List<string>();
                    if (column.IsPrimaryKey) keys.Add("PK");
                    if (column.IsForeignKey) keys.Add("FK");
                    if (column.IsUniqueKey)  keys.Add("UK");
                    var keysText = string.Join(", ", keys);
                    var nullableText = column.IsNullable ? "nullable" : "";

                    var text = ColumnDataTemplate
                        .Replace("{{type}}"      , column.DataType)
                        .Replace("{{columnName}}", column.Name)
                        .Replace("{{keys}}"      , keysText)
                        .Replace("{{nullable}}"  , nullableText);
                    erDiagramSB.AppendLine(text);
                }
                erDiagramSB.AppendLine("}");
            }

            foreach (var relationship in schema.Relationships)
            {
                var cardinalitySymbol = relationship.Cardinality switch
                {
                    Cardinality.ZeroOrOne  => "o|",
                    Cardinality.ZeroOrMany => "o{",
                    Cardinality.OneToOne   => "||",
                    Cardinality.OneOrMany  => "|{"
                };
                var relationshipText = $"{relationship.Parent.Name} ||--{cardinalitySymbol} {relationship.Child.Name} : \"\"";
                erDiagramSB.AppendLine(relationshipText);
            }

            return erDiagramSB.ToString();
        }
    }
}
