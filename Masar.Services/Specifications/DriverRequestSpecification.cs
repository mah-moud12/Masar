using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Services.Specifications;

public class DriverRequestSpecification : BaseSpacification<DriverRequest, int>
{
    public DriverRequestSpecification(DriverRequestQueryParams queryParams, DriverRequestStatus? status = null)
        : base(r =>
            (!status.HasValue || r.Status == status.Value) && 
            (string.IsNullOrEmpty(queryParams.Search) ||
             r.FullName.ToLower().Contains(queryParams.Search.ToLower()) ||
             r.Email.ToLower().Contains(queryParams.Search.ToLower()))
        )
    {
        AddOrderByDesc(r => r.CreatedAt);
        AppyPaginations(queryParams.PageSize, queryParams.PageIndex);
    }
}