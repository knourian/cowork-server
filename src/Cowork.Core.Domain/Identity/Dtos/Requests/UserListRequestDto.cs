using CoWork.Framework.AspNetCore.Requests;

namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record UserListRequestDto : BasicPagedFilter
{
    public string SortField { get; set; } = "Id";
    public SortOrder SortOrder { get; set; } = SortOrder.Ascending;
}
