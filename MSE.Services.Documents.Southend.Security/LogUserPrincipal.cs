using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;

namespace MSE.Services.Documents.Southend.Security
{
    public class LogUserPrincipal : ClaimsPrincipal, IPrincipal
    {
        private int _id;
        private readonly string _username;
        private readonly string _password;
        private bool _acceptedTermsAndConditions;
        private bool _completedTraining;
        private readonly string _emailAddress;
        private readonly string _jobDescription;
        private readonly Guid _adGuid;

        public LogUserPrincipal(
            ClaimsPrincipal principal)
            : base(principal)
        {
            var trust = principal.Claims.FirstOrDefault(c => c.Type == "trust")?.Value;
            Trust = trust;

            var username = principal?.Identity?.Name;
            _username = username;

            var adGuid = principal.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            if (!string.IsNullOrWhiteSpace(adGuid))
                _adGuid = Guid.Parse(adGuid);

            var email = principal.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            _emailAddress = email;

            var job = principal.Claims.FirstOrDefault(c => c.Type == "JobDescription")?.Value;
            _jobDescription = job;
        }

        public LogUserPrincipal(
            string username, 
            int id, 
            string[] roles, 
            bool acceptedTermsAndConditions, 
            bool completedTraining, 
            string password, 
            string emailAddress, 
            string jobDescription, 
            string trust)
        {
            _id = id;
            _username = username;
            _acceptedTermsAndConditions = acceptedTermsAndConditions;
            _completedTraining = completedTraining;
            _password = password;
            _emailAddress = emailAddress;
            _jobDescription = jobDescription;
            Trust = trust;



            var claimIdentity = (ClaimsIdentity)Identity;

            foreach (var role in roles)
            {
                var claim = new Claim("role", role);

                claimIdentity?.AddClaim(claim);
            }
        }



        public string Trust { get; private set; }

        public Guid ADGuid
        {
            get
            {
                return _adGuid;
            }
        }

        public string Username
        {
            get
            {
                return _username;
            }
        }

        public string EmailAddress
        {
            get
            {
                return _emailAddress;
            }
        }

        public string JobDescription
        {
            get
            {
                return _jobDescription;
            }
        }
        
        public int Id
        {
            get
            {
                return _id;
            }

            set
            {
                _id = value;
            }
        }
        
    }
}
