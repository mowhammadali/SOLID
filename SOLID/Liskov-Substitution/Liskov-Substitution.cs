namespace SOLID.Liskov_Substitution.BadSmell
{
    // "کلاس های فرزند بدون تغییر در رفتارشان باید بتوانند جایگزین کلاس های والد شوند."

    // Bad smell ❌
    abstract class Bird
    {
        public abstract void Fly();
    }

    class Stork : Bird
    {
        public override void Fly()
        {
            // Stork flying
        }
    }

    class Otrich : Bird
    {
        public override void Fly()
        {
            throw new InvalidOperationException("Otrich could not fly");
        }
    }
    // "این کلاس بعد از جایگزینی کاملا رفتار والد خود را نقض میکند"
}


//Solution ✅
namespace SOLID.Liskov_Substitution.Solution
{
    abstract class Bird
    {
        public abstract void Eat(); // "رفتار مشترک بین تمام پرندگان"
    }

    public interface IFlyable
    {
        void Fly();
    }

    class Stork : Bird, IFlyable
    {
        public void Fly()
        {
            // Stork flying...
        }

        public override void Eat()
        {
            // Stork eating...
        }
    }

    class Otrich : Bird
    {
        public override void Eat()
        {
            // Otrich eating...
        }
    }
}