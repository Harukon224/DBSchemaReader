using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public interface IRelationship
    {
        ITableInfo  Parent      { get; }
        ITableInfo  Child       { get; }
        Cardinality Cardinality { get; }
    }
}
