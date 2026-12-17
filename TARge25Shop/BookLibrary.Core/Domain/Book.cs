using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BookLibrary.Core.Domain
{
    public class Book
    {
        //get set laused võimaldavad rakendusel lugeda ning kirjutada väärtused, mis tulevad SQL tabelist,
        //mis on seotud selle faili objektiga.
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public int PublishedYear { get; set; }

        public bool IsAvailable { get; set; }
    }
}
