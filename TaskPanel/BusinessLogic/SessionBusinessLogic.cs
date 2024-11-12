    using BusinessLogic.ExceptionBusinessLogic;
    using Domain;
    using Dtos;
    using Repository;
    namespace BusinessLogic;

    public class SessionBusinessLogic
    {
        private readonly IRepository<User, string> _usersRepository;
        private SessionRepository _sessionRepository;
        
        //private User? _loggedUser;

        public SessionBusinessLogic(IRepository<User, string> usersRepository, SessionRepository sessionRepository)
        {
            _usersRepository = usersRepository;
            _sessionRepository = sessionRepository;
            //_sessionRepository.LoggedUser = _usersRepository.GetList().FirstOrDefault();
        }

        public void RefreshSessionUser()
        {
            if (_sessionRepository.LoggedUser?.EmailAddress != null)
            {
                // Cargar el usuario y su papelera de la base de datos nuevamente para tener datos frescos
                var refreshedUser = _usersRepository.FindByParameter(_sessionRepository.LoggedUser.EmailAddress);

                
                
                if (refreshedUser != null)
                {
                    _sessionRepository.LoggedUser = refreshedUser;  // Actualizar el usuario en sesión
                }
            }
        }

        
        public void Login(UserDto userDto)
        {
            User user = _usersRepository.FindByParameter(userDto.Email);
            
            
            if (user == null)
            {
                throw new SessionLogicException($"Could not find user.");
            }
            byte[] userPasswordBytes = System.Text.Encoding.UTF8.GetBytes(user.Password.Trim());
            byte[] inputPasswordBytes = System.Text.Encoding.UTF8.GetBytes(userDto.Password.Trim());

            if (userPasswordBytes.SequenceEqual(inputPasswordBytes))
            {
                _sessionRepository.LoggedUser = user;
            }
            else
            {
                throw new SessionLogicException("Incorrect password.");
            }
        }

        public void Logout()
        {
            _sessionRepository.LoggedUser = null;
        }

        public bool CheckSession()
        {
            return _sessionRepository.LoggedUser != null;
        }

        public User GetSessionUser()
        {
            return _sessionRepository.LoggedUser;
        }    
    }