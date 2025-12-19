using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public interface ISchema
    {
        string                       Name          { get; }
        IReadOnlyList<ITableInfo>    Tables        { get; }
        IReadOnlyList<IRelationship> Relationships { get; }
    }
}
