using MagFlow.Shared.Models;

namespace MagFlow.Web.Pages.Modules.Orders
{
    public partial class Orders : BaseModuleComponent
    {
        protected override Enum _currentSection { get; set; } = SectionsEnums.OrdersModuleSection.OrdersList;

        private bool _isMenuOpened = false;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
