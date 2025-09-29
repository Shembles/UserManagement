using UserManagement.Core.Enums;

namespace UserManagement.Infrastructure.ResultModels
{
    public class ResultListModel<T>
    {
        public ResultListModel()
        {
            Id = (int)EResponseCode.Failed;
        }
        public int Id { get; set; }
        public string? Message { get; set; }
        public IEnumerable<T>? ObjectList { get; set; }
    }
}
