namespace AssetManagementERP.Models
{
    public class MasterArchiveViewModel
    {
        public List<Employee> ArchivedEmployees { get; set; }
        public List<Asset> ArchivedAssets { get; set; }
        public List<Department> ArchivedDepartments { get; set; }
    }
}