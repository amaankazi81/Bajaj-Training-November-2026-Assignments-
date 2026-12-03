using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Carts.Areas.Carts
{
    public class AreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Carts";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapArea("Carts", "Carts");
        }
    }
}