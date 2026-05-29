namespace SOLID.Interface_Segregation.BadSmell
{
    // "یک واسط نباید شامل متد هایی باشد که کلاس مجبور به پیاده سازی بیهوده و غیر ضروری آن شود"

    // Bad smell ❌

    public interface IMachine
    {
        void Print(string document);
        void Scan(string document);
        void Fax(string document);
    }

    public class SimplePrinter : IMachine
    {
        public void Print(string document)
        {
            Console.WriteLine("Printing: " + document);
        }

        public void Scan(string document)
        {
            throw new NotImplementedException("This machin does not have scan");
        }

        public void Fax(string document)
        {
            throw new NotImplementedException("This machin does not have fax");
        }
    }
}


//Solution ✅
namespace SOLID.Interface_Segregation.Solution
{
    public interface IPrinter
    {
        void Print(string document);
    }

    public interface IScanner
    {
        void Scan(string document);
    }

    public interface IFax
    {
        void Fax(string document);
    }


    class SimplePrinter : IPrinter
    {
        public void Print(string document)
        {
            Console.WriteLine("Printing: " + document);
        }
    }

    class SuperMachine : IPrinter, IScanner, IFax
    {
        public void Print(string document) { /* ... */ }
        public void Scan(string document) { /* ... */ }
        public void Fax(string document) { /* ... */ }
    }
}