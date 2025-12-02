namespace  Apex.Core.Infrastructure
{  
    public interface IEntity<T> 
   {
       T Id { get; set; }
   }
}
