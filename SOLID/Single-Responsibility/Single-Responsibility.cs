namespace SOLID.Single_Responsibility.BadSmell
{
    // "هر کلاس / ماژول / متد باید تنها یک مسئولیت را به عهده داشته باشد"

    // Bad smell ❌
    class UserCreator
    {
        public UserCreator(string userName, string email, string password)
        {
            if (!ValidateEmail(email))
            {
                throw new ArgumentException("Invalid email");
            }

            SaveUserToDatabase(userName, email, password);
        }

        public bool ValidateEmail(string email)
        {
            // Validate email...
            return true;
        }

        public void SaveUserToDatabase(string userName, string email, string password)
        {
            // Save to database...
        }
    }
}


//Solution ✅
namespace SOLID.Single_Responsibility.Solution
{
    class UserCreator
    {
        private EmailValidator _EmailValidator;
        private UserRepository _UserRepository;

        public UserCreator(EmailValidator emailValidator, UserRepository userRepository)
        {
            _EmailValidator = emailValidator;
            _UserRepository = userRepository;
        }

        public void CreateUser(string userName, string email, string password)
        {
            if (!_EmailValidator.ValidateEmail(email))
            {
                throw new Exception("Invalid email");
            }

            _UserRepository.SaveToDB(userName, email, password);
        }
    }

    class EmailValidator
    {
        public bool ValidateEmail(string email)
        {
            return email.Contains("@");
        }
    }

    class UserRepository
    {
        public void SaveToDB(string userName, string email, string password)
        {
            // Save to db...
        }
    }
}