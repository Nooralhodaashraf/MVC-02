namespace MVC_02.ViewModel.plan
{
    public class PlanViewModel
    {
        public int id { get; set; }
        public String Name { get; set; }
        public Decimal  Price { get; set; }
        public String Description { get; set; }
        public int DurationDays { get; set; }

        public bool IsActive { get; set; }
    }
}
