using UserManagement.Core.Enums;

namespace UserManagement.Infrastructure.ResultModels
{
    public class ResultModel<T>
    {
        public ResultModel()
        {
            Id = (int)EResponseCode.Failed;
        }
        public int Id { get; set; }
        public string? Message { get; set; }
        public T? Object { get; set; }
    }
}
