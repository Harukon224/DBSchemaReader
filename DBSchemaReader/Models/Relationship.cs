using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public class Relationship(ITableInfo parent, ITableInfo child, Cardinality cardinality) : IRelationship
    {
        public ITableInfo  Parent      { get; } = parent;
        public ITableInfo  Child       { get; } = child;
        public Cardinality Cardinality { get; } = cardinality;
    }
}
