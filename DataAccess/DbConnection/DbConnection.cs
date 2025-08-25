namespace DataAccess.DbConnection
{
    public abstract class DbConnection<T>
    {
        public abstract T GetConnection();
    }
}
