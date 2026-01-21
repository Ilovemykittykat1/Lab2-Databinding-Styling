using System.Collections.ObjectModel;

namespace DataBindingDemo_eCampus
{
    public class People : ObservableCollection<Person>
    {
        public People()
        {
            this.Add(new Person
            {
                Id = 1,
                FirstName = "Mickey",
                LastName = "Mouse",
                HeroName = "The Leader",
                FavePrimaryColor = "Black",
                FaveSecondaryColor = "Red",
                FaveWebsite = "https://disney.com",
                PreferredFontSize = 40
            });

            this.Add(new Person
            {
                Id = 2,
                FirstName = "Minnie",
                LastName = "Mouse",
                HeroName = "The Heart",
                FavePrimaryColor = "Pink",
                FaveSecondaryColor = "White",
                FaveWebsite = "https://disney.com",
                PreferredFontSize = 36
            });

            this.Add(new Person
            {
                Id = 3,
                FirstName = "Donald",
                LastName = "Duck",
                HeroName = "The Temper",
                FavePrimaryColor = "Blue",
                FaveSecondaryColor = "White",
                FaveWebsite = "https://disney.com",
                PreferredFontSize = 34
            });

            this.Add(new Person
            {
                Id = 4,
                FirstName = "Goofy",
                LastName = "Goof",
                HeroName = "The Loyal One",
                FavePrimaryColor = "Green",
                FaveSecondaryColor = "Orange",
                FaveWebsite = "https://disney.com",
                PreferredFontSize = 34
            });

            this.Add(new Person
            {
                Id = 5,
                FirstName = "Pluto",
                LastName = "Dog",
                HeroName = "The Good Boy",
                FavePrimaryColor = "Gold",
                FaveSecondaryColor = "Brown",
                FaveWebsite = "https://disney.com",
                PreferredFontSize = 34
            });
        }
    }
}
