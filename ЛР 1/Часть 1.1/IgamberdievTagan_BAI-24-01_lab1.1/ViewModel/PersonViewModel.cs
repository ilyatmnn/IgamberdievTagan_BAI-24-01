using System;
using System.Collections.ObjectModel;
using WpfApp.Model;

namespace WpfApp.ViewModel
{
    public class PersonViewModel
    {
        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();

        public PersonViewModel()
        {
            this.ListPerson.Add(new Person
            {
                Id = 1,
                RoleId = 1,
                FirstName = "Николай",
                LastName = "Волков",
                Birthday = new DateTime(1979, 09, 05)
            });
            this.ListPerson.Add(new Person
            {
                Id = 2,
                RoleId = 2,
                FirstName = "Елена",
                LastName = "Морозова",
                Birthday = new DateTime(1988, 12, 22)
            });
            this.ListPerson.Add(new Person
            {
                Id = 3,
                RoleId = 3,
                FirstName = "Роман",
                LastName = "Захаров",
                Birthday = new DateTime(1992, 03, 11)
            });
            this.ListPerson.Add(new Person
            {
                Id = 4,
                RoleId = 3,
                FirstName = "Юлия",
                LastName = "Никитина",
                Birthday = new DateTime(1995, 07, 30)
            });
        }
    }
}
