namespace RegisterAndLoginApp.Models
{
    public class UserCollection : IUserManager
    {
        private List<UserModel> _users;

        public UserCollection()
        {
            _users = new List<UserModel>();
            GenerateUserData();
        }

        private void GenerateUserData()
        {
            AddUser(new UserModel
            {
                Username = "Harry",
                PasswordHash = "test1234",
                Salt = "",
                Groups = "admin, users"
            });

            AddUser(new UserModel
            {
                Username = "Megan",
                PasswordHash = "pass5678",
                Salt = "",
                Groups = "users"
            });
        }

        public void AddUser(UserModel user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
        }

        public bool CheckCredentials(string username, string password)
        {
            return _users.Any(u => u.Username == username && u.PasswordHash == password);
        }

        public void DeleteUser(int id)
        {
            _users.RemoveAll(u => u.Id == id);
        }

        public List<UserModel> GetAllUsers()
        {
            return _users;
        }

        public UserModel? GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public UserModel? GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }

        public void UpdateUser(UserModel user)
        {
            var existingUser = GetUserById(user.Id);
            if (existingUser != null)
            {
                var index = _users.IndexOf(existingUser);
                _users[index] = user;
            }
        }
    }
}
