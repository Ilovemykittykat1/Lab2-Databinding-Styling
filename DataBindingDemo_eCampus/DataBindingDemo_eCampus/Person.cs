using System;

namespace DataBindingDemo_eCampus
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string HeroName { get; set; }
        public string FavePrimaryColor { get; set; }
        public string FaveSecondaryColor { get; set; }
        public string FaveWebsite { get; set; }
        public int PreferredFontSize { get; set; }

        public string Initials
        {
            get
            {
                return $"{FirstName[0]}{LastName[0]}";
            }
        }

        public Person()
        {
        }
    }
}
