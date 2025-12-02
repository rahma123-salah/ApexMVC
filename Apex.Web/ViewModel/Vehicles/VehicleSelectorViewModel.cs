namespace Apex.Web.ViewModel.Vehicles
{
    public class VehicleSelectorViewModel
    {
        public List<VehicleMake> VehicleMakes { get; set; } = new();
        public List<VehicleModel> AllModels { get; set; } = new();
        public List<int> AllYears { get; set; } = new();
    }

    public class VehicleMake
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
    }

    public class VehicleModel
    {
        public string Id { get; set; } = "";
        public string MakeId { get; set; } = "";
        public string Name { get; set; } = "";
        public List<int> Years { get; set; } = new();
    }
}
