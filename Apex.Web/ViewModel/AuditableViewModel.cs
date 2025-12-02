namespace Apex.Web.ViewModel
{
    public interface IAuditableViewModel
    {
        DateTime CreatedOn { get; set; }
        string CreatedBy { get; set; }

        DateTime UpdatedOn { get; set; }
        string UpdatedBy { get; set; }
    }

    public class AuditableViewModel<TKey> : ViewModelBase<TKey>, IAuditableViewModel
    {
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }

        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class AuditableViewModel : AuditableViewModel<int>
    {
    }
}
