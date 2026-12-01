using MagFlow.Shared.DTOs.CompanyScope;
using Microsoft.AspNetCore.Components;

namespace MagFlow.Web.Pages.Modules.Orders
{
    public partial class OrdersList
    {
        [Parameter]
        public IReadOnlyList<OrderDTO> Items { get; set; } = [];
    }
}
