namespace Domain.Common
{
    public abstract class BaseEntity<T>
    {
        public T Id { get;set; }
        public DateTimeOffset CreatedAt { get; set; }
        public T CreatedBy { get; set; }
        public DateTimeOffset LastUpdatedAt { get; set; }
        public T LastUpdatedBy
        {
            get; set;
        }
   
    }
}


//tnglpat--_nJrB5E2LMFyiN_HxVR
