
namespace EmployeePanel.Application
{
    public interface ISalaryStrategy
    {
        decimal Calculate(decimal salary);
    }

    public class FullTimeStrategy : ISalaryStrategy
    {
        public decimal Calculate(decimal salary)
        {
            return salary + (salary * 0.10m);
        }
    }
}
