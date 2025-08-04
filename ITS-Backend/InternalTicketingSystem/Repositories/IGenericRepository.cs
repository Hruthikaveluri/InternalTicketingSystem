namespace InternalTicketingSystem.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        public T AddRecord(T entity);

        public List<T> GetAllRecords();

        public List<T> GetRecordByUserID(int id);

        public T GetRecordByID(int id);

        public T UpdateRecord(T entity);

        public int DeleteRecord(int id);


    }
}
