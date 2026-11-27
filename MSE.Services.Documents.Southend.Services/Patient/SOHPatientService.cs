using MSB.Common.Model;
using System.Collections.Generic;
using System;
using MSE.Services.Documents.Southend.Services.PAS;

namespace MSE.Services.Documents.Southend.Services
{
    public class SOHPatientService : IPatientService
    {
        private readonly IPASAPI _pasapi;
        
        public SOHPatientService(
            IPASAPI pasApi)
        {
            _pasapi = pasApi;
        }

        public List<MSB.Common.Model.Patient> GetPatientByIdentifier(string identifier)
        {
            return _pasapi.GetPatientBy(identifier);
        }
    }
}
