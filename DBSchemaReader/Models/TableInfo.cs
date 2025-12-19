using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public class TableInfo(string name, IReadOnlyList<IColumnInfo> columns) : ITableInfo
    {
        public string                     Name    { get; } = name;
        public IReadOnlyList<IColumnInfo> Columns { get; } = columns;
    }
}
