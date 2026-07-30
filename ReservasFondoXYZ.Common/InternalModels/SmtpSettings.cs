using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.InternalModels
{
    public class SmtpSettings
    {
        public string Host {get; set;} = string.Empty;
        public int Port {get; set;}
        public string Name {get; set;} = string.Empty;
        public string Email {get; set; } = string.Empty;
        public string Password {get; set;} = string.Empty;

    }
}