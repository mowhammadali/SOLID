namespace SOLID.Dependency_Inversion.BadSmell
{
    // "کلاس های سطح بالا نباید به کلاس های سطح پایین وابسته باشند. همه ی آنها باید به یک انتزاع وابسته باشند."

    // Bad smell ❌
    class SnappFoodService
    {
        public void Order()
        {
            // Order from Snapp
        }
    }

    class FoodOrdering
    {
        private SnappFoodService _snappFoodService;

        public FoodOrdering()
        {
            _snappFoodService = new SnappFoodService();
            // "وابستگی کامل به کلاس سطح پایین"
        }

        public void OrderFood()
        {
            _snappFoodService.Order();
        }
    }
}


//Solution ✅
namespace SOLID.Dependency_Inversion.Solution
{
    interface IFoodService
    {
        public void Order();
    }

    class SnappFoodService : IFoodService
    {
        public void Order()
        {
            // Order from Snapp
        }
    }

    class TapsiFoodService : IFoodService
    {
        public void Order()
        {
            // Order from Tapsi
        }
    }

    class FoodOrdering
    {
        private IFoodService _foodService;

        public FoodOrdering(IFoodService foodService)
        {
            _foodService = foodService;
        }

        public void OrderFood()
        {
            _foodService.Order();
        }
    }
}
