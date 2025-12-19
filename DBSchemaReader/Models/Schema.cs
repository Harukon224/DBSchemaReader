using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public class Schema(string name, IReadOnlyList<ITableInfo> tables, IReadOnlyList<IRelationship> relationships) : ISchema
    {
        public string                       Name          { get; } = name;
        public IReadOnlyList<ITableInfo>    Tables        { get; } = tables;
        public IReadOnlyList<IRelationship> Relationships { get; } = relationships;
    }
}
