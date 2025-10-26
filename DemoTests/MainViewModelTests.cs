using NUnit.Framework;
using DemoWpf;

namespace DemoTests
{
    public class MainViewModelTests
    {
        [Test]
        public void FullName_Updates_OnFirstOrLastChange()
        {
            var vm = new MainViewModel();
            vm.FirstName = "Anna";
            vm.LastName = "Nowak";
            Assert.That(vm.FullName, Is.EqualTo("Anna Nowak"));
        }

        [Test]
        public void ValidationMessage_Shows_WhenFirstNameEmpty()
        {
            var vm = new MainViewModel();
            vm.FirstName = "";

            vm.SaveCommand.Execute(null);

            Assert.That(vm.ValidationMessage, Is.EqualTo("Imię jest wymagane"));
        }
    }
}
