using BloomCare.Data;
namespace BloomCare.Helpers;
public static class CodeGenerator
{
    // Only internal, fixed table names are accepted; call inside the write transaction.
    public static string Next(DbSession s,string table,string prefix,int digits=4) {
        ValidationHelper.Require(new[]{"customers","services","staff","appointments","invoices","payments"}.Contains(table),"Invalid sequence");
        return prefix+(s.Scalar($"SELECT COALESCE(MAX(id),0)+1 FROM {table}")).ToString(new string('0',digits));
    }
}
