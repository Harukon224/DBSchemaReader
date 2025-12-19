using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public interface ITableInfo
    {
        string                     Name    { get; }
        IReadOnlyList<IColumnInfo> Columns { get; }
    }
}
