using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public interface IColumnInfo
    {
        string Name         { get; }
        string DataType     { get; }
        bool   IsNullable   { get; }
        bool   IsPrimaryKey { get; }
        bool   IsForeignKey { get; }
        bool   IsUniqueKey  { get; }
    }
}
