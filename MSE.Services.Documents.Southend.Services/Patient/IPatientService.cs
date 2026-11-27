using MSB.Common.Model;
using System;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services
{
    public interface IPatientService
    {
        List<MSB.Common.Model.Patient> GetPatientByIdentifier(string identifier);
    }
}
