using System;
using System.Collections.Generic;
using System.Text;

namespace DBSchemaToMermaid.Models
{
    public enum Cardinality
    {
        ZeroOrOne,
        ZeroOrMany,
        OneToOne,
        OneOrMany,
    }
}
