using Microsoft.Data.Sqlite;
using System.Reflection;
using System.Globalization;

namespace BloomCare.Data;

public sealed class Row : Dictionary<string, object?>
{
    public string Str(string key) => TryGetValue(key, out var v) ? Convert.ToString(v, CultureInfo.InvariantCulture) ?? "" : "";
    public long Num(string key) => TryGetValue(key, out var v) && v != null ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : 0;
    public bool Bool(string key) => Num(key) != 0;
}
public sealed class DbSession(SqliteConnection connection, SqliteTransaction? transaction = null)
{
    SqliteCommand Command(string sql, (string, object?)[] args)
    {
        var cmd = connection.CreateCommand();
        cmd.Transaction = transaction; cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }
    public int Exec(string sql, params (string, object?)[] args) { using var cmd = Command(sql, args); return cmd.ExecuteNonQuery(); }
    public long Scalar(string sql, params (string, object?)[] args) {
        using var cmd = Command(sql, args); var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result, CultureInfo.InvariantCulture);
    }
    public List<Row> Query(string sql, params (string, object?)[] args) {
        using var cmd = Command(sql, args); using var reader = cmd.ExecuteReader(); var result = new List<Row>();
        while(reader.Read()) {
            var row = new Row();
            for (int i=0;i<reader.FieldCount;i++) row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            result.Add(row);
        }
        return result;
    }
    public Row? One(string sql, params (string, object?)[] args) => Query(sql, args).FirstOrDefault();
    public long LastId() => Scalar("SELECT last_insert_rowid()");
}
public sealed class Database(string path)
{
    public string Path { get; } = System.IO.Path.GetFullPath(path);
    SqliteConnection Open() {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource=Path, ForeignKeys=true, DefaultTimeout=10 }.ToString());
        c.Open(); return c;
    }
    public T Read<T>(Func<DbSession,T> action) { using var c = Open(); return action(new(c)); }
    public T Write<T>(Func<DbSession,T> action) {
        using var c=Open(); using var tx=c.BeginTransaction(deferred:false);
        var result=action(new(c,tx)); tx.Commit(); return result;
    }
    public void Initialize() {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("BloomCare.Data.schema.sql") ?? throw new InvalidOperationException("Schema not found");
        using var reader=new StreamReader(stream); var schema=reader.ReadToEnd();
        using var c=Open(); new DbSession(c).Exec(schema);
    }
}
