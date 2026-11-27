using MSB.Common.Model;
using System;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services.PAS
{
    public interface IPASAPI
    {
        List<Patient> GetPatientBy(string identifier);
    }
}
