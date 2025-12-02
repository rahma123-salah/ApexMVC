namespace Apex.Web.ViewModel
{
    public abstract class ViewModelBase<TKey>
    {
        public TKey Id { get; set; }
    }

    public abstract class ViewModelBase : ViewModelBase<int>
    {
    }
}
