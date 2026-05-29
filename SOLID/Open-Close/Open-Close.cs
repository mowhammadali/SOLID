namespace SOLID.Open_Close.BadSmell
{
    // "یک کلاس یا ماژول برای توسعه باید باز باشد ولی برای تغییر بسته باشد"

    // Bad smell ❌
    class Notification
    {
        public void SendNotif(string serviceType)
        {
            if (serviceType == "email")
            {
                // Send by email
            }
            else if (serviceType == "SMS")
            {
                // Send by SMS
            }
        }
    }
    // "در این کلاس متد این متد برای تغییر بسته نیست ولی منطق این متد مدام باید تغییر بکند"
}


//Solution ✅
namespace SOLID.Open_Close.Solution
{
    abstract class Notification
    {
        public abstract void SendNotif();
    }

    class EmailServer : Notification
    {
        public override void SendNotif()
        {
            // Send by email
        }
    }

    class SMSService : Notification
    {
        public override void SendNotif()
        {
            // Send by SMS
        }
    }
    // "در این حالت خود ماهیت متد قابل تغییر نیست ولی برای توسعه باز است اگر سرویس جدیدی اضافه شود یک کلاس جدید میسازیم"
}
