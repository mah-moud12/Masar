using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Shared;
using Masar.Shared.Enums;

namespace Masar.Services.Specifications
{
    internal class EndUserWithDriverSpecification : BaseSpacification<EndUser, int>
    {
        public EndUserWithDriverSpecification(EndUserQueryParams queryParams)
            : base(u =>
                (string.IsNullOrEmpty(queryParams.Search) || u.FullName.ToLower().Contains(queryParams.Search.ToLower()))
            )
        {

            AddIncludeString("DriverRequests.Driver");

            switch (queryParams.Sort)
            {
                case SortedInfo.CreatedAtAsc:
                    AddOrderByAsc(u => u.CreateAt);
                    break;
                case SortedInfo.CreatedAtDesc:
                    AddOrderByDesc(u => u.CreateAt);
                    break;
                case SortedInfo.NameAsc:
                    AddOrderByAsc(u => u.FullName);
                    break;
                case SortedInfo.NameDesc:
                    AddOrderByDesc(u => u.FullName);
                    break;
                default:
                    AddOrderByDesc(u => u.Id);
                    break;
            }

            AppyPaginations(queryParams.PageSize, queryParams.PageIndex);
        }

        public EndUserWithDriverSpecification(int id) : base(u => u.Id == id)
        {

            AddIncludeString("DriverRequests.Driver");
        }
    }
}