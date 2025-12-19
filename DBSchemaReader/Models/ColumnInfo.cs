using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public class ColumnInfo(string name, string dataType, bool isNullable, bool isPrimaryKey, bool isForeignKey, bool isUniqueKey) : IColumnInfo
    {
        public string Name         { get; } = name;
        public string DataType     { get; } = dataType;
        public bool   IsNullable   { get; } = isNullable;
        public bool   IsPrimaryKey { get; } = isPrimaryKey;
        public bool   IsForeignKey { get; } = isForeignKey;
        public bool   IsUniqueKey  { get; } = isUniqueKey;
    }
}
