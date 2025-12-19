using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using DBSchemaToMermaid.Models;

namespace DBSchemaReader
{
    public class DBSchemaReader(Func<DbConnection> connectionFactory)
    {
        public Func<DbConnection> ConnectionFactory { get; } = connectionFactory;

        public ISchema GetSchema(string schemaName)
        {
            // MetaDataCollections
            const string TABLES              = "Tables";
            const string COLUMNS             = "Columns";
            const string INDEX_COLUMNS       = "IndexColumns";
            const string PRIMARY_KEYS        = "PrimaryKeys";
            const string FOREIGN_KEY_COLUMNS = "ForeignKeyColumns";
            const string UNIQUE_KEYS         = "UniqueKeys";
            const string FOREIGN_KEYS        = "ForeignKeys";

            // ColumnsData
            const string DATA_TYPE                   = "DATATYPE";
            const string TABLE_NAME                  = "TABLE_NAME";
            const string COLUMN_NAME                 = "COLUMN_NAME";
            const string INDEX_NAME                  = "INDEX_NAME";
            const string NULLABLE                    = "NULLABLE";
            const string PRIMARY_KEY_TABLE_NAME      = "PRIMARY_KEY_TABLE_NAME";
            const string FOREIGN_KEY_CONSTRAINT_NAME = "FOREIGN_KEY_CONSTRAINT_NAME";
            const string CONSTRAINT_NAME             = "CONSTRAINT_NAME";

            using var connection = ConnectionFactory();
            connection.Open();

            var tablesSchemaDT            = connection.GetSchema(TABLES             , [schemaName]);
            var columnsSchemaDT           = connection.GetSchema(COLUMNS            , [schemaName]);
            var indexColumnsSchemaDT      = connection.GetSchema(INDEX_COLUMNS      , [schemaName]);
            var primaryKeysSchemaDT       = connection.GetSchema(PRIMARY_KEYS       , [schemaName]);
            var uniqueKeysSchemaDT        = connection.GetSchema(UNIQUE_KEYS        , [schemaName]);
            var foreignKeysSchemaDT       = connection.GetSchema(FOREIGN_KEYS       , [schemaName]);
            var foreignKeyColumnsSchemaDT = connection.GetSchema(FOREIGN_KEY_COLUMNS, [schemaName]);

            connection.Close();

            var tableInfoList = new List<ITableInfo>();
            var tableSchemaRows = tablesSchemaDT.Select().OrderBy(row => row[TABLE_NAME].ToString());
            foreach (var tableSchemaRow in tableSchemaRows)
            {
                var tableName = tableSchemaRow[TABLE_NAME].ToString();

                var columnInfoList = new List<IColumnInfo>();
                var columnSchemaRows = columnsSchemaDT.Select().Where(row => row[TABLE_NAME].ToString() == tableName);
                foreach (var columnSchemaRow in columnSchemaRows)
                {
                    var dataType = columnSchemaRow[DATA_TYPE].ToString();
                    var columnName = columnSchemaRow[COLUMN_NAME].ToString();

                    bool hasIndex = (indexColumnsSchemaDT.Select()
                        .Any(row => row[TABLE_NAME].ToString() == tableName && row[COLUMN_NAME].ToString() == columnName));
                    DataRow indexColumnSchemaRow;
                    string indexName = string.Empty;
                    if (hasIndex)
                    {
                        indexColumnSchemaRow = indexColumnsSchemaDT.Select()
                            .First(row => row[TABLE_NAME].ToString() == tableName && row[COLUMN_NAME].ToString() == columnName);
                        indexName = indexColumnSchemaRow[INDEX_NAME].ToString()!;
                    }

                    bool isIncludedColumn(DataRow row)
                    {
                        return row[TABLE_NAME].ToString() == tableName && row[INDEX_NAME].ToString() == indexName;
                    }

                    bool isPrimaryKey = (hasIndex && primaryKeysSchemaDT.Select().Any(row => isIncludedColumn(row)));
                    bool isForeignKey = (foreignKeyColumnsSchemaDT.Select().Any(row => row[TABLE_NAME].ToString() == tableName && row[COLUMN_NAME].ToString() == columnName));
                    bool isUniqueKey = (hasIndex && uniqueKeysSchemaDT.Select().Any(row => isIncludedColumn(row)));

                    var isNullable = (columnSchemaRow[NULLABLE].ToString() == "Y");

                    var columnInfo = new ColumnInfo(columnName!, dataType!, isNullable, isPrimaryKey, isForeignKey, isUniqueKey);
                    columnInfoList.Add(columnInfo);
                }
                var tableInfo = new TableInfo(tableName!, columnInfoList);
                tableInfoList.Add(tableInfo);
            }

            var relationships = new List<IRelationship>();
            var foreignKeyRows = foreignKeysSchemaDT.Select();
            foreach (DataRow foreignKeyRow in foreignKeyRows)
            {
                var primaryKeyTableName = foreignKeyRow[PRIMARY_KEY_TABLE_NAME].ToString();
                var foreignKeyConstraintName = foreignKeyRow[FOREIGN_KEY_CONSTRAINT_NAME].ToString();
                var foreignKeyColumnRow = foreignKeyColumnsSchemaDT.Select()
                    .First(row => row[CONSTRAINT_NAME].ToString() == foreignKeyConstraintName);
                var foreignKeyTableName = foreignKeyColumnRow[TABLE_NAME].ToString();
                var foreignKeyColumnName = foreignKeyColumnRow[COLUMN_NAME].ToString();
                var columnRow = columnsSchemaDT.Select()
                    .First(row => row[TABLE_NAME].ToString() == foreignKeyTableName
                                  && row[COLUMN_NAME].ToString() == foreignKeyColumnName);
                var isNullable = (columnRow[NULLABLE].ToString() == "Y");
                var isUniqueKey = (uniqueKeysSchemaDT.Select()
                    .Any(row => row[CONSTRAINT_NAME].ToString() == foreignKeyConstraintName));
                var cardinality = GetCardinality(isUniqueKey, isNullable);

                var parentTableInfo = tableInfoList.First(table => table.Name == primaryKeyTableName);
                var childTableInfo = tableInfoList.First(table => table.Name == foreignKeyTableName);
                var relationship = new Relationship(parentTableInfo, childTableInfo, cardinality);
                relationships.Add(relationship);
            }

            return new Schema(schemaName, tableInfoList, relationships);
        }

        public static Cardinality GetCardinality(bool isUniqueKey, bool isNullable) =>
            (isUniqueKey, isNullable) switch
            {
                (true , true ) => Cardinality.ZeroOrOne,
                (true , false) => Cardinality.OneToOne,
                (false, true ) => Cardinality.ZeroOrMany,
                (false, false) => Cardinality.OneOrMany
            };
    }
}
