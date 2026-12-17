using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Core.Domain
{
    public class Reader
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
